using Kmic.BuildingBlocks.Application.Access;
using Kmic.BuildingBlocks.Application.Execution;
using Kmic.BuildingBlocks.Application.Messaging;
using Kmic.BuildingBlocks.Application.Security;
using Kmic.BuildingBlocks.Domain.Results;
using Kmic.Identity.Domain.Errors;
using Kmic.Identity.Domain.Roles;
using Kmic.Identity.Domain.Sessions;
using Kmic.Identity.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace Kmic.Identity.Application.Authentication.SwitchRole;

public sealed class SwitchRoleCommandHandler(
    IUserRepository users,
    ISessionRepository sessions,
    IIdentityCommandReads db,
    IExecutionContext execution,
    IAccessTokenIssuer tokens,
    ISecurityEventWriter securityEvents,
    TimeProvider time) : ICommandHandler<SwitchRoleCommand, AuthTokens>
{
    public async ValueTask<Result<AuthTokens>> Handle(SwitchRoleCommand command, CancellationToken cancellationToken)
    {
        var access = execution.Access ?? throw new InvalidOperationException("切换角色需要已登录的用户身份。");
        var loadedSession = await sessions.GetForUpdateAsync(access.SessionId, null, cancellationToken);
        var loadedUser = await users.GetForUpdateAsync(access.UserId, null, cancellationToken);
        if (loadedSession.IsFailure || loadedUser.IsFailure)
        {
            return IdentityErrors.RoleNotSwitchable;
        }

        var user = loadedUser.Value;
        var active = user.HasRole(command.RoleId)
            && await db.Roles.AnyAsync(r => r.Id == command.RoleId && r.Status == RoleStatus.Active, cancellationToken);
        // 模拟会话锁定在发起时指定的目标角色，不允许切换
        if (!active || loadedSession.Value.IsImpersonation)
        {
            return IdentityErrors.RoleNotSwitchable;
        }

        var session = loadedSession.Value;
        session.SwitchRole(command.RoleId);
        user.RecordRoleUsed(command.RoleId);
        securityEvents.Write(new SecurityEvent("RoleSwitched", SecuritySeverity.Info, null) { ResourceType = nameof(Role), ResourceId = command.RoleId.Value });

        // 仅换发绑定新角色的访问令牌，不轮换刷新令牌
        var now = time.GetUtcNow();
        var accessToken = tokens.Issue(user.Id, session.Id, command.RoleId, ClientKinds.Claim(session.ClientType), now);
        return new AuthTokens(accessToken.Value, "Bearer", (int)(accessToken.ExpiresAt - now).TotalSeconds, null, user.PasswordChangeRequired);
    }
}
