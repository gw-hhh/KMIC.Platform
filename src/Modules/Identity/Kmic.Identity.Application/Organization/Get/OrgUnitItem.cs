using Kmic.BuildingBlocks.Domain.Identifiers;
using Kmic.Identity.Domain.Organization;

namespace Kmic.Identity.Application.Organization.Get;

/// <summary>组织单元列表项</summary>
public sealed record OrgUnitItem(OrgUnitId Id, OrgUnitId? ParentId, string Name, string? Code, OrgUnitStatus Status, int SortOrder);
