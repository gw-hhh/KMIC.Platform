namespace Kmic.BuildingBlocks.Infrastructure.Messaging;

/// <summary>消息容量保护配置</summary>
/// <remarks>阈值应高于数据库自动扩容触发线，容量保护仅作最终兜底</remarks>
public sealed class AdmissionOptions
{
    /// <summary>容量与消息积压采样间隔，Api 与 Worker 实例均会运行采样器</summary>
    public TimeSpan SampleInterval { get; set; } = TimeSpan.FromSeconds(30);

    /// <summary>软线触发阈值，即数据库已用空间占总容量的比例</summary>
    public double SoftRatio { get; set; } = 0.85;

    /// <summary>硬线触发阈值，即数据库已用空间占总容量的比例</summary>
    public double HardRatio { get; set; } = 0.95;

    /// <summary>触发软线的未完成消息字节数下限，低于此值说明空间占用非消息积压所致</summary>
    public long MinUnfinishedBytes { get; set; } = 256L * 1024 * 1024;

    /// <summary>解除软线的未完成消息字节数低水位，须连续两个采样周期不高于此值才恢复正常</summary>
    public long LowWaterBytes { get; set; } = 64L * 1024 * 1024;
}
