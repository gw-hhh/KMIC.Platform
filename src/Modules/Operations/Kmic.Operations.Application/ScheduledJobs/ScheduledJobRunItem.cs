using Kmic.Operations.Domain.Jobs;

namespace Kmic.Operations.Application.ScheduledJobs;

/// <summary>定时任务执行记录项</summary>
public sealed record ScheduledJobRunItem(
    Guid Id,
    string JobName,
    DateTimeOffset ScheduledFireTime,
    DateTimeOffset StartedAt,
    DateTimeOffset? FinishedAt,
    long? DurationMs,
    JobRunTrigger Trigger,
    Guid? TriggeredBy,
    string? TriggeredByName,
    JobRunStatus Status,
    int? ItemsProcessed,
    string? Note,
    string? ErrorCode,
    string? ErrorMessage,
    string InstanceId,
    string? TraceId);
