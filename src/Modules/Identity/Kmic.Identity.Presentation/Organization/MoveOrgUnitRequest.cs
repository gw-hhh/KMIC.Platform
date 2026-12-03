using Kmic.BuildingBlocks.Domain.Identifiers;

namespace Kmic.Identity.Presentation.Organization;

public sealed record MoveOrgUnitRequest(long ExpectedVersion, OrgUnitId NewParentId);
