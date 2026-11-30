namespace Kmic.BuildingBlocks.Contracts.Messaging;

/// <summary>
/// 声明集成消息的名称与版本
/// </summary>
/// <remarks>
/// 发生不兼容变更时须保持名称不变并递增 <see cref="Version" /> 新建消息类
/// </remarks>
[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
public sealed class IntegrationMessageAttribute(string name) : Attribute
{
    /// <summary>敏感消息凭据的有效期上限，单位秒</summary>
    public const int MaxSecretLifetimeSeconds = 600;

    /// <summary>消息名称</summary>
    public string Name { get; } = name;

    /// <summary>版本号，从 1 开始</summary>
    public int Version { get; init; } = 1;

    /// <summary>
    /// 是否含短时凭据，例如短信验证码
    /// </summary>
    /// <remarks>
    /// 启用时须同步指定 <see cref="SecretLifetimeSeconds" />，且仅限请求型消息声明
    /// </remarks>
    public bool CarriesSecret { get; init; }

    /// <summary>敏感凭据有效期，单位秒</summary>
    public int SecretLifetimeSeconds { get; init; }
}
