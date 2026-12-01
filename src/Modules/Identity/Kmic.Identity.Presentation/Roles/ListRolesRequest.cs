namespace Kmic.Identity.Presentation.Roles;

public sealed record ListRolesRequest(string? Q, string[]? Status, int Page = 1, int PageSize = 20, string? Sort = null);
