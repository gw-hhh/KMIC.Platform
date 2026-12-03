namespace Kmic.Identity.Application.Authentication.GetMe;

/// <summary>当前登录用户信息</summary>
/// <param name="Roles">已获授且启用的角色</param>
/// <param name="Permissions">当前角色的权限点</param>
/// <param name="BusinessTimeZone">业务时区（IANA ID）</param>
public sealed record MeResponse(
    Guid UserId,
    string Account,
    string DisplayName,
    string? EnglishName,
    Guid? OrgUnitId,
    MeRole CurrentRole,
    IReadOnlyList<MeRole> Roles,
    IReadOnlyList<string> Permissions,
    long AuthorizationVersion,
    bool PasswordChangeRequired,
    bool HasPassword,
    bool Impersonating,
    Guid? ImpersonatorUserId,
    bool ImpersonationAllowsWrite,
    string BusinessTimeZone);
