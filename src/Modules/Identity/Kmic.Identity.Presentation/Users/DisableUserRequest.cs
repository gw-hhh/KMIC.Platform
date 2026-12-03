namespace Kmic.Identity.Presentation.Users;

public sealed record DisableUserRequest(long ExpectedVersion, string? Reason);
