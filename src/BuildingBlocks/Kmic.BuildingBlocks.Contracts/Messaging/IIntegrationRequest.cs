namespace Kmic.BuildingBlocks.Contracts.Messaging;

/// <summary>集成请求消息，如发送通知</summary>
/// <remarks>仅限平台基础模块定义，业务模块间须用集成事件</remarks>
public interface IIntegrationRequest : IIntegrationMessage;
