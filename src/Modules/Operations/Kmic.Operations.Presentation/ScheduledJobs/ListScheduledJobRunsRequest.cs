using System.ComponentModel;

namespace Kmic.Operations.Presentation.ScheduledJobs;

/// <param name="After">翻页游标，首页不传</param>
public sealed record ListScheduledJobRunsRequest(string? After, [property: DefaultValue(50)] int Limit = 50);
