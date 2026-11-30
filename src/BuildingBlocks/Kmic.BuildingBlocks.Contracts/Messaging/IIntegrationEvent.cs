namespace Kmic.BuildingBlocks.Contracts.Messaging;

/// <summary>
/// 集成事件
/// </summary>
/// <remarks>
/// 须携带订阅方所需的全部数据，订阅方不得回查发布方
/// </remarks>
public interface IIntegrationEvent : IIntegrationMessage;
