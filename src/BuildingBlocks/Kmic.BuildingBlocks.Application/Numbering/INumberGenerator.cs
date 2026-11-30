namespace Kmic.BuildingBlocks.Application.Numbering;

/// <summary>业务编号生成器</summary>
/// <remarks>取号会锁定计数器记录直至事务结束，调用方应尽量将取号放在命令处理器的最后一步，以缩短锁持有时间。</remarks>
public interface INumberGenerator
{
    /// <summary>生成下一个业务编号，仅可在命令事务中调用</summary>
    ValueTask<string> NextAsync(string rule, string? partition = null, CancellationToken ct = default);
}
