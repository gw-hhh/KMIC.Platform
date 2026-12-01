namespace Kmic.Operations.Presentation.ScheduledJobs;

/// <param name="ExpectedVersion">预期版本号，取自列表中的 overrideVersion</param>
public sealed record RestoreJobDefaultRequest(long ExpectedVersion);
