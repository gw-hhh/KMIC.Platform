namespace Kmic.BuildingBlocks.Contracts.Messaging;

/// <summary>快照事件，来源版本号位于消息信封而非载荷内</summary>
public interface ISnapshotEvent : IIntegrationEvent
{
    /// <summary>源数据 ID</summary>
    Guid SourceId { get; }
}
