using Kmic.BuildingBlocks.Domain.Identifiers;

namespace Kmic.Identity.Application.Users.Get;

/// <summary>用户的角色授予信息</summary>
public sealed record UserGrantItem(
    RoleId RoleId,
    string? RoleName,
    bool RoleIsActive,
    bool RoleIsProtected,
    DateTimeOffset GrantedAt,
    UserId GrantedBy,
    string? GrantedByName,
    IReadOnlyList<UserAnchorItem> Anchors);
