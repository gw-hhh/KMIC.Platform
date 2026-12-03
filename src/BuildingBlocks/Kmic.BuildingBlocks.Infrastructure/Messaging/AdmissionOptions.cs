namespace Kmic.BuildingBlocks.Infrastructure.Messaging;

/// <summary>消息容量保护配置</summary>
/// <remarks>阈值应高于数据库自动扩容触发线，容量保护仅作最终兜底</remarks>
public sealed class AdmissionOptions
{
    /// <summary>容量采样间隔（Api 与 Worker 均运行）</summary>
    public TimeSpan SampleInterval { get; set; } = TimeSpan.FromSeconds(30);

    /// <summary>软线阈值（数据库已用空间占比）</summary>
    public double SoftRatio { get; set; } = 0.85;

    /// <summary>硬线阈值（数据库已用空间占比）</summary>
    public double HardRatio { get; set; } = 0.95;

    /// <summary>触发软线的未完成消息字节下限（低于此值不算积压）</summary>
    public long MinUnfinishedBytes { get; set; } = 256L * 1024 * 1024;

    /// <summary>解除软线的低水位字节数（须连续两周期不高于此值）</summary>
    public long LowWaterBytes { get; set; } = 64L * 1024 * 1024;
}
