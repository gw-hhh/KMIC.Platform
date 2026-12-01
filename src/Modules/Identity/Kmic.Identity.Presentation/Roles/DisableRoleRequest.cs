namespace Kmic.Identity.Presentation.Roles;

public sealed record DisableRoleRequest(long ExpectedVersion, string? Reason);
