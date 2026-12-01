namespace Kmic.Sample.Presentation.Specimens;

public sealed record ListSpecimensRequest(string? Q, string[]? Status, int Page = 1, int PageSize = 20, string? Sort = null);
