namespace Kmic.Notifications.Presentation.Deliveries;

/// <param name="Channel">Email 或 Sms</param>
/// <param name="Status">Pending、Sending、Sent、Failed、Skipped、Captured</param>
/// <param name="From">创建时间起（含）</param>
/// <param name="To">创建时间止（不含）</param>
public sealed record ListDeliveriesRequest(
    Guid? RecipientUserId,
    string? Channel,
    string? Status,
    string? TemplateKey,
    DateTimeOffset? From,
    DateTimeOffset? To,
    int Page = 1,
    int PageSize = 20,
    string? Sort = null);
