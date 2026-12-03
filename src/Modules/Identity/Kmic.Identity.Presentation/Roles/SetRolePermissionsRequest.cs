namespace Kmic.Identity.Presentation.Roles;

public sealed record SetRolePermissionsRequest(long ExpectedVersion, IReadOnlyList<string> Permissions);
