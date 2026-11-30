using Kmic.BuildingBlocks.Domain.Results;

namespace Kmic.BuildingBlocks.Application.Locking;

/// <summary>事务级咨询锁</summary>
/// <remarks>仅可在命令事务中调用，持有的锁随当前事务结束自动释放。</remarks>
public interface ITransactionLocks
{
    /// <summary>批量获取事务级共享锁</summary>
    /// <remarks>内部会先按锁键排序再依次加锁，以消除多键并发加锁时的死锁环路；等待超时时返回 Common.TransientConflict。</remarks>
    Task<Result> AcquireSharedAsync(string scope, IReadOnlyCollection<Guid> ids, TimeSpan timeout, CancellationToken ct);

    /// <summary>尝试批量获取事务级排他锁</summary>
    /// <remarks>自动跳过已被其他事务持有的锁键，仅返回本次成功加锁的 ID 集合。</remarks>
    Task<IReadOnlySet<Guid>> TryAcquireExclusiveAsync(string scope, IReadOnlyCollection<Guid> ids, CancellationToken ct);
}
