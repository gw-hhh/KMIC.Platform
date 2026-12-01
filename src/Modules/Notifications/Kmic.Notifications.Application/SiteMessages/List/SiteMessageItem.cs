using Kmic.Notifications.Domain.SiteMessages;

namespace Kmic.Notifications.Application.SiteMessages.List;

/// <summary>站内消息列表项</summary>
/// <param name="Link">点击跳转的站内地址</param>
public sealed record SiteMessageItem(
    SiteMessageId Id,
    string Title,
    string Body,
    string? Link,
    string Category,
    DateTimeOffset SentAt,
    bool IsRead,
    DateTimeOffset? ReadAt);
