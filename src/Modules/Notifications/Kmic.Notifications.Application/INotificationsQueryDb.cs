using Kmic.Notifications.Domain.Captured;
using Kmic.Notifications.Domain.Deliveries;
using Kmic.Notifications.Domain.SiteMessages;
using Kmic.Notifications.Domain.Templates;

namespace Kmic.Notifications.Application;

/// <summary>Notifications 只读查询入口，站内消息须按收件人过滤</summary>
public interface INotificationsQueryDb
{
    IQueryable<SiteMessage> SiteMessages { get; }

    IQueryable<NotificationTemplate> Templates { get; }

    IQueryable<TemplateVersion> TemplateVersions { get; }

    /// <summary>投递记录，影子属性列名见 DeliveryColumns</summary>
    IQueryable<Delivery> Deliveries { get; }

    IQueryable<CapturedMessage> CapturedMessages { get; }
}
