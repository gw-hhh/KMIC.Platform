using Kmic.BuildingBlocks.Domain.Identifiers;
using Kmic.Files.Domain.Files;

namespace Kmic.Files.Application.Administration;

/// <summary>存储问题列表项</summary>
/// <param name="FileName">文件记录不存在时为空</param>
public sealed record StorageIssueItem(
    StorageIssueId Id,
    StoredFileId FileId,
    string? FileName,
    StorageIssueKind Kind,
    string? ObjectVersionId,
    DateTimeOffset FoundAt,
    StorageIssueStatus Status,
    DateTimeOffset? ResolvedAt,
    UserId? ResolvedBy,
    string? ResolutionNote,
    long Version);
