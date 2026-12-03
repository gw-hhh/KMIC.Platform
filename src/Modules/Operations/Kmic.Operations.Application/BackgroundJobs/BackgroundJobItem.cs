using System.Text.Json;
using Kmic.Operations.Domain.Jobs;

namespace Kmic.Operations.Application.BackgroundJobs;

/// <summary>后台作业信息，不含作业参数</summary>
/// <param name="SubmittedBy">提交人 ID，系统提交时为空</param>
/// <param name="StartedAt">首次执行时间</param>
/// <param name="ProgressTotal">总数量，未知时为空</param>
public sealed record BackgroundJobItem(
    Guid Id,
    string Module,
    string JobType,
    string JobName,
    BackgroundJobStatus Status,
    Guid? SubmittedBy,
    string? SubmittedByName,
    DateTimeOffset SubmittedAt,
    DateTimeOffset? StartedAt,
    DateTimeOffset? FinishedAt,
    long ProgressDone,
    long? ProgressTotal,
    string? ProgressMessage,
    Guid? ResultFileId,
    JsonElement? ResultSummary,
    string? ErrorCode,
    string? ErrorMessage,
    int Attempts,
    DateTimeOffset? CancelRequestedAt,
    Guid? CancelRequestedBy,
    string? CancelRequestedByName);
