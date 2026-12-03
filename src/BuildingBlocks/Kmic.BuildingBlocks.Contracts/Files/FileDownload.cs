namespace Kmic.BuildingBlocks.Contracts.Files;

/// <summary>文件下载信息</summary>
/// <remarks>返回此类型的查询必须标注 [AuditedRead]</remarks>
public sealed record FileDownload(Guid FileId, string StorageKey, string Name, string ContentType, long Size, string Sha256, string FileType);
