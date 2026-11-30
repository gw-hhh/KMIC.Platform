using System.Globalization;
using Kmic.BuildingBlocks.Application.Execution;
using Kmic.BuildingBlocks.Application.Locking;
using Kmic.BuildingBlocks.Domain.Errors;
using Kmic.BuildingBlocks.Domain.Results;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Kmic.BuildingBlocks.Infrastructure.Pipeline;

internal sealed class TransactionLocks(IExecutionContext execution, CommandTransaction transaction, ModuleWriteContexts contexts) : ITransactionLocks
{
    private const string TimeoutSetting = "lock_timeout";

    public async Task<Result> AcquireSharedAsync(string scope, IReadOnlyCollection<Guid> ids, TimeSpan timeout, CancellationToken ct)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(scope);
        ArgumentNullException.ThrowIfNull(ids);
        if (!execution.InCommand || transaction.Module is not { } module)
        {
            throw new InvalidOperationException("事务级咨询锁仅限在命令事务中获取，以随事务提交或回滚自动释放。");
        }

        if (ids.Count == 0)
        {
            return Result.Success();
        }

        // 去重并按咨询锁键升序加锁，消除多资源并发场景下的环形等待死锁
        var keys = ids.Distinct().Select(id => LockKeys.Of(scope, id)).Distinct().Order().ToList();
        var database = contexts.Get(module).Database;

        // set_config(..., true) 仅对当前事务局部生效，取锁完成后立即恢复原值，避免影响同事务后续语句；
        // 若加锁超时抛出 55P03，命令事务将随后回滚，无需在异常路径手工还原
        var previous = (await database.SqlQuery<string>($"SELECT current_setting('lock_timeout') AS \"Value\"").ToListAsync(ct)).Single();
        await database.ExecuteSqlAsync($"SELECT set_config({TimeoutSetting}, {timeout.TotalMilliseconds.ToString("0", CultureInfo.InvariantCulture) + "ms"}, true)", ct);
        try
        {
            foreach (var key in keys)
            {
                await database.ExecuteSqlAsync($"SELECT pg_advisory_xact_lock_shared({key})", ct);
            }
        }
        catch (Exception exception) when (IsLockTimeout(exception))
        {
            return CommonErrors.TransientConflict;
        }

        await database.ExecuteSqlAsync($"SELECT set_config({TimeoutSetting}, {previous}, true)", ct);
        return Result.Success();
    }

    public async Task<IReadOnlySet<Guid>> TryAcquireExclusiveAsync(string scope, IReadOnlyCollection<Guid> ids, CancellationToken ct)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(scope);
        ArgumentNullException.ThrowIfNull(ids);
        if (!execution.InCommand || transaction.Module is not { } module)
        {
            throw new InvalidOperationException("事务级咨询锁仅限在命令事务中获取，以随事务提交或回滚自动释放。");
        }

        var database = contexts.Get(module).Database;
        var acquired = new HashSet<Guid>();
        // 按咨询锁键升序尝试拿锁，维持全局一致的锁获取顺序
        foreach (var id in ids.Distinct().OrderBy(i => LockKeys.Of(scope, i)))
        {
            var key = LockKeys.Of(scope, id);
            var taken = (await database.SqlQuery<bool>($"SELECT pg_try_advisory_xact_lock({key}) AS \"Value\"").ToListAsync(ct)).Single();
            if (taken)
            {
                acquired.Add(id);
            }
        }

        return acquired;
    }

    // PostgreSQL 55P03（lock_not_available）表示等锁耗时超过当前 lock_timeout
    private static bool IsLockTimeout(Exception exception) =>
        exception is PostgresException { SqlState: "55P03" } || exception.InnerException is PostgresException { SqlState: "55P03" };
}
