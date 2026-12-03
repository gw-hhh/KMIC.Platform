using Kmic.BuildingBlocks.Domain.Identifiers;

namespace Kmic.Identity.Presentation.Organization;

public sealed record AssignUserOrgUnitRequest(long ExpectedVersion, OrgUnitId? OrgUnitId);
