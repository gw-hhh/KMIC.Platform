using System.Text.Json.Serialization;
using Kmic.BuildingBlocks.Domain.Identifiers;
using Kmic.Identity.Domain.Roles;

namespace Kmic.Identity.Application.Roles.List;

/// <summary>角色列表项</summary>
/// <param name="IsBuiltIn">是否内置（拥有全部权限点）</param>
public sealed record RoleListItem(
    RoleId Id,
    string Name,
    string? Description,
    RoleStatus Status,
    bool IsProtected,
    bool IsBuiltIn,
    int SortOrder,
    int HolderCount,
    [property: JsonPropertyName("version")] long ConcurrencyVersion);
