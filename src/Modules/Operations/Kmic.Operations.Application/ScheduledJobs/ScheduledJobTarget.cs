namespace Kmic.Operations.Application.ScheduledJobs;

/// <summary>定时任务策略与动作目录的评估目标</summary>
public sealed record ScheduledJobTarget(string Name, bool IsDeclared, bool HasOverride);
