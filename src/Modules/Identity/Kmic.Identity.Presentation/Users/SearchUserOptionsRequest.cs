namespace Kmic.Identity.Presentation.Users;

public sealed record SearchUserOptionsRequest(string? Q, int Page = 1, int PageSize = 20);
