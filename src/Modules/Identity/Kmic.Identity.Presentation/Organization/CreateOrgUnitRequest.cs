using Kmic.BuildingBlocks.Domain.Identifiers;

namespace Kmic.Identity.Presentation.Organization;

public sealed record CreateOrgUnitRequest(long ExpectedVersion, OrgUnitId ParentId, string Name, string? Code);
