namespace Kmic.BuildingBlocks.Application.Events;

/// <summary>提交后回调，仅用于可失败的轻量动作；需可靠投递请发集成事件</summary>
public interface IAfterCommit
{
    /// <summary>注册提交后异步动作，失败仅记警告日志且不回滚事务</summary>
    void Enqueue(Func<CancellationToken, ValueTask> action);

    /// <summary>提交后失效指定标签的缓存</summary>
    void InvalidateTags(params IEnumerable<string> tags);
}
