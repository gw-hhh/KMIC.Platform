namespace Kmic.Files.Contracts;

/// <summary>已写入对象存储、待登记的生成文件</summary>
/// <param name="ObjectVersionId">对象版本 ID，未开启版本控制时为空</param>
/// <param name="RequestedBy">请求人 ID，可为空</param>
/// <param name="ExpiresAt">未关联时的清理到期时间</param>
public sealed record GeneratedFile(
    Guid FileId,
    string StorageKey,
    string? ObjectVersionId,
    string Name,
    string FileType,
    string ContentType,
    long Size,
    string Sha256,
    string Source,
    Guid? RequestedBy,
    DateTimeOffset ExpiresAt);
