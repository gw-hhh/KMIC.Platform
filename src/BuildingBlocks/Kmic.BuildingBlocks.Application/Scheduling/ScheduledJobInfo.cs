namespace Kmic.BuildingBlocks.Application.Scheduling;

/// <summary>定时任务在调度器中的运行状态</summary>
/// <param name="EffectiveCron">当前生效的 Cron 表达式，停用或未同步时为 null</param>
/// <param name="NextFireTime">下次触发时刻，无活跃触发器时为 null</param>
public sealed record ScheduledJobInfo(
    string Name,
    string Module,
    string DisplayName,
    string DefaultCron,
    Misfire Misfire,
    string? EffectiveCron,
    DateTimeOffset? NextFireTime)
{
    /// <summary>是否启用调度，为 false 时仅支持手动触发</summary>
    public bool IsScheduled => EffectiveCron is not null;
}
