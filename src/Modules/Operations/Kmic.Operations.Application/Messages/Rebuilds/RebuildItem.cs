using Kmic.Operations.Domain.Messages;

namespace Kmic.Operations.Application.Messages.Rebuilds;

/// <summary>读模型重建记录</summary>
/// <param name="Missing">源端不存在的行数</param>
public sealed record RebuildItem(
    string Module,
    Guid RunId,
    string Subscription,
    string ReadModel,
    Guid JobId,
    RebuildRunStatus Status,
    long Scanned,
    long Missing,
    DateTimeOffset StartedAt,
    DateTimeOffset? FinishedAt);
