namespace Kmic.Identity.Application.Roles.Get;

/// <summary>角色拥有的权限点</summary>
/// <param name="DisplayName">代码目录已移除时为空</param>
/// <param name="Retired">是否已从代码目录移除</param>
public sealed record RolePermissionItem(string Code, string? DisplayName, bool Retired);
