namespace Kmic.Identity.Presentation.SecurityEvents;

public sealed record ListSecurityEventsRequest(DateTimeOffset From, DateTimeOffset To, string? Type, Guid? UserId, string? ClientIp, string? Account, int Page = 1, int PageSize = 20, string? Sort = null);
