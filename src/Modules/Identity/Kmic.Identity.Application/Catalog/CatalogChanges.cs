namespace Kmic.Identity.Application.Catalog;

/// <summary>目录同步的变更明细</summary>
public sealed record CatalogChanges(
    int PermissionsAdded,
    int PermissionsUpdated,
    int PermissionsRetired,
    int ScopeObjectsAdded,
    int ScopeObjectsRetired,
    IReadOnlyDictionary<string, string> Renames);
