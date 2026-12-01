using System.Text.Json.Serialization;
using Kmic.BuildingBlocks.Domain.Identifiers;
using Kmic.Identity.Domain.Users;

namespace Kmic.Identity.Application.Users.List;

/// <summary>用户列表项</summary>
public sealed record UserListItem(
    UserId Id,
    string Account,
    string DisplayName,
    string? EmployeeNo,
    string? Mobile,
    UserStatus Status,
    OrgUnitId? OrgUnitId,
    string? OrgUnitName,
    IReadOnlyList<UserRoleBrief> Roles,
    [property: JsonPropertyName("version")] long ConcurrencyVersion);
