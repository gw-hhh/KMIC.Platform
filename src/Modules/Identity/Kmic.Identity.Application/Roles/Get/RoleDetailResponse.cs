using System.Text.Json.Serialization;
using Kmic.BuildingBlocks.Domain.Identifiers;
using Kmic.Identity.Domain.Roles;

namespace Kmic.Identity.Application.Roles.Get;

/// <summary>角色详情</summary>
/// <param name="IsBuiltIn">是否内置（拥有全部权限点）</param>
public sealed record RoleDetailResponse(
    RoleId Id,
    [property: JsonPropertyName("version")] long ConcurrencyVersion,
    string Name,
    string? Description,
    RoleStatus Status,
    bool IsProtected,
    bool IsBuiltIn,
    int SortOrder,
    RoleScopeLevel DefaultScopeLevel,
    IReadOnlyList<RolePermissionItem> Permissions,
    IReadOnlyList<RoleDataScopeItem> DataScopes,
    int HolderCount,
    IReadOnlyList<string> AllowedActions);
