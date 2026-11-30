namespace Kmic.BuildingBlocks.Application.Events;

/// <summary>事务提交后回调，仅用于允许失败的轻量后续动作</summary>
/// <remarks>需要可靠投递或最终一致性保障的业务操作，请通过 Outbox 发布集成事件。</remarks>
public interface IAfterCommit
{
    /// <summary>注册提交后执行的异步动作</summary>
    /// <remarks>执行失败时仅记录警告日志，不会回滚已提交的数据库事务。</remarks>
    void Enqueue(Func<CancellationToken, ValueTask> action);

    /// <summary>提交后失效指定标签的缓存</summary>
    void InvalidateTags(params IEnumerable<string> tags);
}
