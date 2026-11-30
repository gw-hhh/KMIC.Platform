namespace Kmic.BuildingBlocks.Contracts.Messaging;

/// <summary>
/// 集成请求消息，例如发送通知
/// </summary>
/// <remarks>
/// 仅限平台基础模块定义，业务模块之间统一使用集成事件
/// </remarks>
public interface IIntegrationRequest : IIntegrationMessage;
