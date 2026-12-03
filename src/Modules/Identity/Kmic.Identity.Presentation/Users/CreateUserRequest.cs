namespace Kmic.Identity.Presentation.Users;

public sealed record CreateUserRequest(string Account, string DisplayName, string? EnglishName, string? EmployeeNo, string? Mobile, string? Email);
