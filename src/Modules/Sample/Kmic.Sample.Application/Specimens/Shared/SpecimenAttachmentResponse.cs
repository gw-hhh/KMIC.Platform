namespace Kmic.Sample.Application.Specimens.Shared;

/// <summary>示例附件，保存关联时的文件名、大小（字节）与类型快照</summary>
public sealed record SpecimenAttachmentResponse(Guid Id, string Name, long Size, string FileType);
