using Kmic.BuildingBlocks.Domain.Identifiers;
using Kmic.Files.Domain.Files;

namespace Kmic.Files.Application.Administration;

/// <summary>文件列表项，不含存储键</summary>
/// <param name="FileType">未登记写入结果时为空</param>
/// <param name="Size">字节数，未登记写入结果时为空</param>
/// <param name="UploadedBy">上传人或生成请求人 ID</param>
public sealed record FileListItem(
    StoredFileId Id,
    string Name,
    string? FileType,
    long? Size,
    string Profile,
    UserId? UploadedBy,
    DateTimeOffset UploadedAt,
    StoredFileStatus Status,
    DateTimeOffset? ExpiresAt,
    long Version);
