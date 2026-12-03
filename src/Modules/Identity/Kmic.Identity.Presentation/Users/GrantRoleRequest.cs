using Kmic.BuildingBlocks.Domain.Identifiers;

namespace Kmic.Identity.Presentation.Users;

/// <param name="Anchors">为空时以用户所属组织为起点</param>
public sealed record GrantRoleRequest(long ExpectedVersion, RoleId RoleId, IReadOnlyList<OrgUnitId>? Anchors);
