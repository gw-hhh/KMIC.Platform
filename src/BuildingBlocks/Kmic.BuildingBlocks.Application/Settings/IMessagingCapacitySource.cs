namespace Kmic.BuildingBlocks.Application.Settings;

/// <summary>消息容量保护配置来源，未注册或未配置时跳过检查</summary>
public interface IMessagingCapacitySource
{
    /// <summary>读取容量配置及更新时间，未配置时返回 <see langword="null"/></summary>
    Task<MessagingCapacity?> ReadAsync(CancellationToken ct);
}
