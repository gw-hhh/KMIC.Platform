using Kmic.Identity.Domain.Roles;

namespace Kmic.Identity.Application.Roles;

/// <summary>角色管理策略的评估目标</summary>
/// <param name="OperatorIsProtected">操作者当前角色是否受保护</param>
public sealed record RoleTarget(Role Role, bool OperatorIsProtected);
