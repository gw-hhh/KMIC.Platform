using Kmic.BuildingBlocks.Domain.Identifiers;

namespace Kmic.Identity.Application.Users.Get;

/// <summary>角色授予的组织锚点</summary>
public sealed record UserAnchorItem(OrgUnitId OrgUnitId, string? Name);
