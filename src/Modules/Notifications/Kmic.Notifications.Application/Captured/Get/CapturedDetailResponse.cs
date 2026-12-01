using Kmic.Notifications.Domain.Captured;
using Kmic.Notifications.Domain.Deliveries;

namespace Kmic.Notifications.Application.Captured.Get;

/// <summary>捕获内容详情</summary>
/// <param name="Address">未脱敏的收件地址</param>
/// <param name="Role">邮件收件方式</param>
public sealed record CapturedDetailResponse(CapturedMessageId Id, DeliveryId DeliveryId, DeliveryChannel Channel, string Address, DeliveryRole Role, string Subject, string Body, DateTimeOffset CapturedAt);
