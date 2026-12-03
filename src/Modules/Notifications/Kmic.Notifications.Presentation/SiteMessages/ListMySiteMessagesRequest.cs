namespace Kmic.Notifications.Presentation.SiteMessages;

public sealed record ListMySiteMessagesRequest(bool? Unread, string? Category, int Page = 1, int PageSize = 20, string? Sort = null);
