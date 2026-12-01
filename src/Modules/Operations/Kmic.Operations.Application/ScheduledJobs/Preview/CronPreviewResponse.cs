namespace Kmic.Operations.Application.ScheduledJobs.Preview;

/// <summary>Cron 触发时间预览</summary>
public sealed record CronPreviewResponse(IReadOnlyList<DateTimeOffset> NextFireTimes);
