using Kmic.BuildingBlocks.Domain.Results;

namespace Kmic.BuildingBlocks.Application.Integration;

/// <summary>放弃死信前的守卫校验器，负责调度接收方注册的检查策略</summary>
public interface IAbandonGuard
{
    /// <summary>校验指定收件箱死信当前是否允许放弃</summary>
    /// <remarks>未注册检查策略或策略校验通过时返回成功；消息类型未注册或载荷反序列化失败时返回失败，防止绕过业务检查直接丢弃消息。</remarks>
    Task<Result> CheckAsync(DeadMessageDetail message, CancellationToken ct);
}
