using Kmic.Notifications.Domain.Captured;
using Kmic.Notifications.Domain.Deliveries;

namespace Kmic.Notifications.Application.Captured.List;

/// <summary>捕获内容列表项，不含正文</summary>
/// <param name="Address">未脱敏的收件地址</param>
/// <param name="Role">邮件收件方式</param>
public sealed record CapturedListItem(CapturedMessageId Id, DeliveryId DeliveryId, DeliveryChannel Channel, string Address, DeliveryRole Role, string Subject, DateTimeOffset CapturedAt);
