namespace Kmic.Operations.Application.ScheduledJobs.List;

/// <summary>定时任务配置、调度状态与最近执行记录</summary>
/// <param name="ActiveCron">调度器当前 Cron，无触发器时为空</param>
/// <param name="InSync">调度状态是否与配置一致</param>
/// <param name="AllowedActions">Edit、RestoreDefault、RunNow</param>
public sealed record ScheduledJobItem(
    string Name,
    string Module,
    string DisplayName,
    bool IsDeclared,
    string? DefaultCron,
    bool? OverrideEnabled,
    string? OverrideCron,
    long? OverrideVersion,
    bool Enabled,
    string? Cron,
    string? ActiveCron,
    DateTimeOffset? NextFireTime,
    bool InSync,
    ScheduledJobRunItem? LastRun,
    IReadOnlyList<string> AllowedActions);
