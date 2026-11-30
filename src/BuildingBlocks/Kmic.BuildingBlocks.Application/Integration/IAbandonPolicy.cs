using Kmic.BuildingBlocks.Contracts.Messaging;
using Kmic.BuildingBlocks.Domain.Results;

namespace Kmic.BuildingBlocks.Application.Integration;

/// <summary>放弃收件箱死信前的前置检查策略，由接收方模块实现并注册</summary>
/// <remarks>当放弃死信可能遗留中间状态或破坏业务不变量时，须实现并注册本策略以拦截高风险放弃操作。</remarks>
public interface IAbandonPolicy<in TMessage>
    where TMessage : IIntegrationMessage
{
    /// <summary>判断消息当前是否允许放弃</summary>
    /// <remarks>返回失败时，错误信息用于向运维说明不可放弃的具体原因。</remarks>
    ValueTask<Result> CheckAsync(TMessage message, CancellationToken ct);
}
