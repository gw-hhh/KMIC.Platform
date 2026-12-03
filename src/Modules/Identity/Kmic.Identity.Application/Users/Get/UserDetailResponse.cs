using System.Text.Json.Serialization;
using Kmic.BuildingBlocks.Domain.Identifiers;
using Kmic.Identity.Domain.Users;

namespace Kmic.Identity.Application.Users.Get;

/// <summary>用户详情</summary>
/// <param name="LoginLockedUntil">登录等待或锁定的截止时间，无限制时为空</param>
/// <param name="ActiveSessionCount">未作废且未过绝对到期时间的会话数</param>
public sealed record UserDetailResponse(
    UserId Id,
    [property: JsonPropertyName("version")] long ConcurrencyVersion,
    string Account,
    string DisplayName,
    string? EnglishName,
    string? EmployeeNo,
    string? Mobile,
    string? Email,
    UserStatus Status,
    OrgUnitId? OrgUnitId,
    string? OrgUnitName,
    bool HasPassword,
    bool PasswordChangeRequired,
    DateTimeOffset? PasswordChangedAt,
    DateTimeOffset? LoginLockedUntil,
    IReadOnlyList<UserGrantItem> Grants,
    int ActiveSessionCount,
    IReadOnlyList<string> AllowedActions);
