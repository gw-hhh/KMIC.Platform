using System.ComponentModel;

namespace Kmic.Operations.Presentation.BackgroundJobs;

/// <param name="Status">Queued、Running、Succeeded、Failed、Cancelling、Cancelled</param>
/// <param name="After">翻页游标，首页不传</param>
public sealed record ListBackgroundJobsRequest(
    string? Module,
    string? JobType,
    string? Status,
    Guid? SubmittedBy,
    string? After,
    [property: DefaultValue(50)] int Limit = 50);
