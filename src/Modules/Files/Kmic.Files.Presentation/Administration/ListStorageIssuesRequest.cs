namespace Kmic.Files.Presentation.Administration;

public sealed record ListStorageIssuesRequest(string[]? Status, int Page = 1, int PageSize = 20, string? Sort = null);
