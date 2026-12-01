namespace Kmic.Files.Application;

/// <summary>存储对象</summary>
/// <param name="CreatedAt">创建时间，不含时间时为空</param>
public sealed record InventoryObject(string Key, Guid FileId, DateTimeOffset? CreatedAt);
