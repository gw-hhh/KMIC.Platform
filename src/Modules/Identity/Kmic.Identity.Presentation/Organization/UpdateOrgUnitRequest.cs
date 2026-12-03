namespace Kmic.Identity.Presentation.Organization;

public sealed record UpdateOrgUnitRequest(long ExpectedVersion, string Name, string? Code);
