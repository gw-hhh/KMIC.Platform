using Kmic.BuildingBlocks.Application.Access;
using Kmic.BuildingBlocks.Application.Authorization;
using Kmic.BuildingBlocks.Application.Execution;
using Kmic.BuildingBlocks.Application.Security;
using Kmic.BuildingBlocks.Domain.Identifiers;
using Kmic.BuildingBlocks.Domain.Results;
using Kmic.Identity.Application.Authentication;
using Kmic.Identity.Application.Authorization;
using Kmic.Identity.Application.Users;
using Kmic.Identity.Domain.Errors;
using Kmic.Identity.Domain.Roles;
using Kmic.Identity.Domain.Sessions;
using Kmic.Identity.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Kmic.Identity.Application.Impersonation.Start;

public sealed class StartImpersonationCommandHandler(
    IUserRepository users,
    ISessionRepository sessions,
    IIdentityCommandReads db,
    IResourceAuthorizer<UserTarget, UserAdminAction> authorizer,
    IAllowedActions<UserTarget> allowedActions,
    IAccessTokenIssuer tokens,
    IOptions<SessionLifetimeOptions> sessionOptions,
    ISecurityEventWriter securityEvents,
    TimeProvider time,
    IOperatorRecheck recheck,
    IExecutionContext execution) : AuthorizationAdminCommandHandler<StartImpersonationCommand, AuthTokens>(recheck, execution)
{
    protected override async ValueTask<Result<AuthTokens>> ExecuteAsync(StartImpersonationCommand command, IAccessContext access, CancellationToken cancellationToken)
    {
        // 禁止嵌套模拟，确保能明确追溯实际操作人
        if (access.ImpersonatorUserId is not null)
        {
            return IdentityErrors.ImpersonationDenied;
        }

        var loaded = await UserAdminLoading.LoadForAsync(users, db, authorizer, command.TargetUserId, null, UserAdminAction.Impersonate, access, cancellationToken);
        if (loaded.IsFailure)
        {
            return loaded.Error;
        }

        var target = loaded.Value;
        if (!target.CanLogin)
        {
            return IdentityErrors.InvalidState;
        }

        var role = await ChooseRoleAsync(target, command.RoleId, cancellationToken);
        if (role is null)
        {
            return IdentityErrors.ImpersonationDenied.WithDetail(command.RoleId is null ? "目标用户没有可用角色" : "目标用户未获授该角色，或该角色已停用");
        }

        // 按目标用户策略判断是否允许写入；写入权限在创建时固定，会话期间不可变更
        var allowsWrite = allowedActions.For(await UserTargets.BuildAsync(db, target, access, cancellationToken)).Contains(UserAdminAction.ImpersonateWrite.Code, StringComparer.Ordinal);
        var now = time.GetUtcNow();
        var lifetime = sessionOptions.Value.ImpersonationLifetime;
        var session = Session.StartImpersonation(target.Id, role.Id, access.UserId, allowsWrite, command.Reason, ClientType.Web, Truncate(command.UserAgent, 200), command.ClientIp, now, lifetime);
        sessions.Add(session);

        securityEvents.Write(new SecurityEvent("ImpersonationStarted", SecuritySeverity.High, allowsWrite ? "Write" : "ReadOnly")
        {
            ResourceType = "User",
            ResourceId = target.Id.Value,
            Details = new Dictionary<string, string>(StringComparer.Ordinal)
            {
                ["reason"] = Truncate(command.Reason, 200) ?? string.Empty,
                ["sessionId"] = session.Id.Value.ToString(),
                ["roleId"] = role.Id.Value.ToString(),
            },
        });

        // 模拟会话不签发刷新令牌，也不要求操作者替目标用户改密；每次请求实时核验会话状态，撤销立即生效
        var accessToken = tokens.Issue(target.Id, session.Id, role.Id, ClientKinds.Claim(ClientType.Web), now, lifetime);
        return new AuthTokens(accessToken.Value, "Bearer", (int)(accessToken.ExpiresAt - now).TotalSeconds, null, PasswordChangeRequired: false);
    }

    // 指定角色须已授予目标用户且处于启用状态；未指定时优先沿用上次角色，否则取排序最前的启用角色
    private async Task<Role?> ChooseRoleAsync(User target, RoleId? requested, CancellationToken ct)
    {
        List<RoleId> granted = [.. target.Grants.Select(g => g.RoleId)];
        if (granted.Count == 0)
        {
            return null;
        }

        var active = await db.Roles.Where(r => granted.Contains(r.Id) && r.Status == RoleStatus.Active).OrderBy(r => r.SortOrder).ThenBy(r => r.Name).ToListAsync(ct);
        return requested is { } id ? active.Find(r => r.Id == id) : active.Find(r => r.Id == target.LastRoleId) ?? active.FirstOrDefault();
    }

    private static string? Truncate(string? text, int length) => text is null || text.Length <= length ? text : text[..length];
}
