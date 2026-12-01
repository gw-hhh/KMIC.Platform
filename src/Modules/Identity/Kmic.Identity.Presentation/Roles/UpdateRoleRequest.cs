namespace Kmic.Identity.Presentation.Roles;

public sealed record UpdateRoleRequest(long ExpectedVersion, string Name, string? Description, int SortOrder);
