namespace Kmic.BuildingBlocks.Contracts.Notifications;

/// <summary>通知模板数据模型</summary>
/// <remarks>所有字段值须在发送前准备完毕，模板渲染阶段不再回查数据</remarks>
public interface INotificationModel<TSelf>
    where TSelf : INotificationModel<TSelf>
{
    /// <summary>示例数据，供管理页预览与启动时校验默认模板</summary>
    static abstract TSelf Example { get; }

    /// <summary>默认主题，站内消息中作为标题</summary>
    static abstract string DefaultSubject { get; }

    /// <summary>默认正文，邮件渠道支持 HTML</summary>
    static abstract string DefaultBody { get; }

    /// <summary>纯文本默认正文，未指定时沿用 DefaultBody</summary>
    static virtual string DefaultTextBody => TSelf.DefaultBody;
}
