using Kmic.Identity.Domain.Roles;

namespace Kmic.Identity.Presentation.Roles;

/// <param name="SortOrder">登录选角列表排序</param>
/// <param name="DefaultScopeLevel">Self、OrgUnit、OrgUnitAndBelow、All</param>
public sealed record CreateRoleRequest(string Name, string? Description, int SortOrder, RoleScopeLevel DefaultScopeLevel);
