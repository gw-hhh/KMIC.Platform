using Kmic.BuildingBlocks.Domain.Identifiers;

namespace Kmic.BuildingBlocks.Application.Scheduling;

public interface IScheduledJobControl
{
    /// <summary>检查当前实例是否已声明指定任务</summary>
    bool IsDeclared(string name);

    /// <summary>列出当前实例声明的所有定时任务及其调度状态</summary>
    Task<IReadOnlyList<ScheduledJobInfo>> ListAsync(CancellationToken ct);

    /// <summary>将代码默认值与设置表覆盖值同步至集群触发器</summary>
    Task SyncAsync(CancellationToken ct);

    /// <summary>手动触发一次定时任务</summary>
    /// <remarks>若任务正在执行或已有触发在排队，将拒绝本次触发并返回对应状态。</remarks>
    Task<ScheduledJobTriggerOutcome> TriggerAsync(string name, UserId by, CancellationToken ct);

    /// <summary>校验 Cron 表达式并按业务时区计算后续触发时间</summary>
    CronPreview Preview(string cron, DateTimeOffset after, int count);
}
