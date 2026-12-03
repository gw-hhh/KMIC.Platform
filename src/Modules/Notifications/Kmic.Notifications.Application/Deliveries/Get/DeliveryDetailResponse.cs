using Kmic.BuildingBlocks.Domain.Identifiers;
using Kmic.Notifications.Domain.Deliveries;
using Kmic.Notifications.Domain.Notifications;

namespace Kmic.Notifications.Application.Deliveries.Get;

/// <summary>投递详情</summary>
/// <param name="Role">邮件收件方式</param>
/// <param name="RecipientUserId">系统内收件人 ID，外部收件人为空</param>
/// <param name="Body">敏感投递发送成功、最终失败或跳过后为空</param>
/// <param name="Attempts">已领取次数</param>
public sealed record DeliveryDetailResponse(
    DeliveryId Id,
    NotificationId NotificationId,
    DeliveryChannel Channel,
    DeliveryRole Role,
    DeliveryStatus Status,
    DeliverySkipReason? SkipReason,
    UserId? RecipientUserId,
    string AddressMasked,
    string Subject,
    string? Body,
    string TemplateKey,
    int TemplateVersion,
    DeliveryPriority Priority,
    int Attempts,
    DateTimeOffset? NextAttemptAt,
    string? LastError,
    string? ProviderMessageId,
    DateTimeOffset? SentAt,
    DateTimeOffset CreatedAt,
    DateTimeOffset? AbandonedAt,
    string? AbandonReason);
