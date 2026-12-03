using Kmic.BuildingBlocks.Domain.Identifiers;

namespace Kmic.Identity.Application.Authorization.Explain;

/// <summary>授权诊断结果</summary>
/// <param name="Usable">当前能否以该角色登录</param>
/// <param name="Permissions">权限点编码，不能登录时为空集合</param>
/// <param name="DataScope">所查范围对象的数据范围，未指定或不能登录时为空</param>
public sealed record AuthorizationExplanation(
    UserId UserId,
    string UserName,
    RoleId RoleId,
    string RoleName,
    long RoleVersion,
    bool Usable,
    string? UnusableReason,
    IReadOnlyList<string> Permissions,
    DataScopeExplanation? DataScope);
