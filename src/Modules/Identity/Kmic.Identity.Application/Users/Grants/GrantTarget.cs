using Kmic.BuildingBlocks.Domain.Identifiers;
using Kmic.Identity.Domain.Users;

namespace Kmic.Identity.Application.Users.Grants;

/// <summary>角色授予策略的评估目标</summary>
/// <param name="OperatorIsProtected">操作者当前角色是否受保护</param>
/// <param name="WouldRemoveLastProtectedHolder">收回后是否不再存在可登录的已启用受保护角色持有人</param>
public sealed record GrantTarget(User User, RoleId RoleId, bool RoleIsProtected, bool RoleIsActive, bool OperatorIsProtected, bool WouldRemoveLastProtectedHolder);
