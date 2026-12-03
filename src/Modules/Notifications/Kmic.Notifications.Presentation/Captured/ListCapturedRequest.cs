namespace Kmic.Notifications.Presentation.Captured;

/// <param name="Channel">Email 或 Sms</param>
public sealed record ListCapturedRequest(string? Channel, int Page = 1, int PageSize = 20, string? Sort = null);
