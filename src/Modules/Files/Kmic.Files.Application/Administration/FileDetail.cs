using Kmic.BuildingBlocks.Application.Auditing;
using Kmic.BuildingBlocks.Domain.Identifiers;
using Kmic.Files.Domain.Files;

namespace Kmic.Files.Application.Administration;

/// <summary>文件详情，不含内容或存储键</summary>
/// <param name="FileType">未登记写入结果时为空</param>
/// <param name="UploadedBy">上传人或生成请求人 ID</param>
public sealed record FileDetail(
    StoredFileId Id,
    long Version,
    string Name,
    string? FileType,
    string? ContentType,
    long? Size,
    string? Sha256,
    string Profile,
    UserId? UploadedBy,
    DateTimeOffset UploadedAt,
    StoredFileStatus Status,
    DateTimeOffset? ExpiresAt,
    string? RejectReason,
    DateTimeOffset? PurgedAt,
    UserId? PurgedBy,
    string? PurgeReason,
    DateTimeOffset? ObjectDeletedAt,
    DateTimeOffset? HistoryPurgedAt,
    string? HistoryPurgeNote,
    IReadOnlyList<FileReferenceItem> References,
    IReadOnlyList<StateHistoryItem> History);
