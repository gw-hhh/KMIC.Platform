namespace Kmic.BuildingBlocks.Infrastructure.External;

/// <summary>外部客户端调用配置</summary>
public sealed class ExternalClientOptions
{
    /// <summary>单次调用含重试在内的总超时时间</summary>
    public TimeSpan TotalTimeout { get; set; } = TimeSpan.FromSeconds(30);

    /// <summary>单次请求尝试超时时间</summary>
    public TimeSpan AttemptTimeout { get; set; } = TimeSpan.FromSeconds(10);

    /// <summary>GET 与 HEAD 读请求失败时是否自动重试，写请求不重试</summary>
    public bool RetryReads { get; set; } = true;
}
