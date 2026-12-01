namespace Kmic.Identity.Application.Catalog;

/// <summary>目录同步结果</summary>
public sealed record CatalogSyncResult(bool Changed, CatalogChanges? Changes);
