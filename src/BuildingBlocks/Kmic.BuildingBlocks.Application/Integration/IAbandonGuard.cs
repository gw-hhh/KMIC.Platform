using Kmic.BuildingBlocks.Domain.Results;

namespace Kmic.BuildingBlocks.Application.Integration;

/// <summary>放弃死信前的守卫校验器</summary>
public interface IAbandonGuard
{
    /// <summary>校验收件箱死信是否允许放弃，未注册消息类型或反序列化失败时拒绝</summary>
    Task<Result> CheckAsync(DeadMessageDetail message, CancellationToken ct);
}
