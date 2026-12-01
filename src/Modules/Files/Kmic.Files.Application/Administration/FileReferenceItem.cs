namespace Kmic.Files.Application.Administration;

/// <summary>业务对象对文件的引用</summary>
public sealed record FileReferenceItem(string OwnerModule, string OwnerType, Guid OwnerId, DateTimeOffset AttachedAt);
