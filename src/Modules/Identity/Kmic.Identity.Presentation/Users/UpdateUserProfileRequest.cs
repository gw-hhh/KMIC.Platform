namespace Kmic.Identity.Presentation.Users;

public sealed record UpdateUserProfileRequest(long ExpectedVersion, string Account, string DisplayName, string? EnglishName, string? EmployeeNo, string? Mobile, string? Email);
