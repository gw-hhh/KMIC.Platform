using Kmic.BuildingBlocks.Contracts.Messaging;
using Kmic.BuildingBlocks.Domain.Results;

namespace Kmic.BuildingBlocks.Application.Integration;

/// <summary>放弃收件箱死信前的前置检查策略，避免遗留中间状态或破坏业务不变量</summary>
public interface IAbandonPolicy<in TMessage>
    where TMessage : IIntegrationMessage
{
    /// <summary>判断消息是否允许放弃，失败原因将展示给运维</summary>
    ValueTask<Result> CheckAsync(TMessage message, CancellationToken ct);
}
