using Kmic.Identity.Domain.Users;

namespace Kmic.Identity.Application.Users;

/// <summary>用户管理策略的评估目标</summary>
/// <param name="OperatorIsProtected">操作者当前角色是否受保护</param>
/// <param name="IsLastProtectedHolder">是否最后一位可登录的受保护角色持有人</param>
public sealed record UserTarget(User User, bool OperatorIsProtected, bool HoldsProtectedRole, bool IsLastProtectedHolder);
