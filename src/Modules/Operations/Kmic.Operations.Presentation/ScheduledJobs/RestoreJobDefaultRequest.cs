namespace Kmic.Operations.Presentation.ScheduledJobs;

/// <param name="ExpectedVersion">取自列表 overrideVersion</param>
public sealed record RestoreJobDefaultRequest(long ExpectedVersion);
