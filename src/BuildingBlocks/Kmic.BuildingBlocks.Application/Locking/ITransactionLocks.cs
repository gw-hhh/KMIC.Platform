using Kmic.BuildingBlocks.Domain.Results;

namespace Kmic.BuildingBlocks.Application.Locking;

/// <summary>事务级咨询锁，仅限命令事务内调用，随事务结束自动释放</summary>
public interface ITransactionLocks
{
    /// <summary>批量获取事务共享锁（按锁键排序防死锁），超时返 Common.TransientConflict</summary>
    Task<Result> AcquireSharedAsync(string scope, IReadOnlyCollection<Guid> ids, TimeSpan timeout, CancellationToken ct);

    /// <summary>尝试批量获取事务级排他锁，跳过已被占用的键并返回成功 ID</summary>
    Task<IReadOnlySet<Guid>> TryAcquireExclusiveAsync(string scope, IReadOnlyCollection<Guid> ids, CancellationToken ct);
}
