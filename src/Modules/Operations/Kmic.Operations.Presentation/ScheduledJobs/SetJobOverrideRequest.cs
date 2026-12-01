namespace Kmic.Operations.Presentation.ScheduledJobs;

/// <param name="ExpectedVersion">取自列表 overrideVersion</param>
public sealed record SetJobOverrideRequest(bool? Enabled, string? Cron, long? ExpectedVersion);
