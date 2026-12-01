namespace Kmic.BuildingBlocks.Contracts.Notifications;

/// <summary>声明通知模板</summary>
[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
public sealed class NotificationTemplateAttribute(string key, string displayName) : Attribute
{
    /// <summary>默认发件账号名，对应 Notifications:Email:Senders</summary>
    public const string DefaultSenderProfile = "Default";

    /// <summary>模板键</summary>
    public string Key { get; } = key;

    /// <summary>显示名称</summary>
    public string DisplayName { get; } = displayName;

    /// <summary>通知发送渠道</summary>
    public NotificationChannels Channels { get; init; } = NotificationChannels.None;

    /// <summary>发件账号名，仅对邮件渠道生效</summary>
    public string SenderProfile { get; init; } = DefaultSenderProfile;

    /// <summary>是否含短时凭据，如验证码</summary>
    /// <remarks>启用时仅限通过 SendSecretNotification 发送</remarks>
    public bool CarriesSecret { get; init; }
}
