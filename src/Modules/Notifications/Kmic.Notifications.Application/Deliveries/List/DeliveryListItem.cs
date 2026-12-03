using Kmic.BuildingBlocks.Domain.Identifiers;
using Kmic.Notifications.Domain.Deliveries;

namespace Kmic.Notifications.Application.Deliveries.List;

/// <summary>投递列表项，不含正文</summary>
/// <param name="RecipientUserId">系统内收件人 ID，外部收件人为空</param>
/// <param name="Attempts">已领取次数</param>
public sealed record DeliveryListItem(
    DeliveryId Id,
    DeliveryChannel Channel,
    DeliveryStatus Status,
    DeliverySkipReason? SkipReason,
    UserId? RecipientUserId,
    string AddressMasked,
    string TemplateKey,
    int TemplateVersion,
    int Attempts,
    string? LastError,
    DateTimeOffset? SentAt,
    DateTimeOffset CreatedAt,
    bool Abandoned);
