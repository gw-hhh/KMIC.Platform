namespace Kmic.Identity.Application.Roles.Catalogs;

/// <summary>权限点目录项</summary>
public sealed record PermissionItem(string Code, string Module, string Group, string DisplayName, bool Sensitive);
