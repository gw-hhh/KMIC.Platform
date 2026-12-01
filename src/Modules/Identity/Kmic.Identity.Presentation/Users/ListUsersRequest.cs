using Kmic.BuildingBlocks.Domain.Identifiers;

namespace Kmic.Identity.Presentation.Users;

/// <param name="OrgUnitId">仅筛选直属该组织的用户</param>
public sealed record ListUsersRequest(string? Q, string[]? Status, RoleId? RoleId, OrgUnitId? OrgUnitId, int Page = 1, int PageSize = 20, string? Sort = null);
