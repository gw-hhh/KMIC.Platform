namespace Kmic.BuildingBlocks.Infrastructure.Pipeline;

public sealed class IdempotencyOptions
{
    public const string Section = "Kmic:Idempotency";

    /// <summary>处理中记录的租约占用时长</summary>
    /// <remarks>若原处理进程崩溃，需待租约过期后才允许同一幂等键的后续请求接管。</remarks>
    public TimeSpan LeaseDuration { get; set; } = TimeSpan.FromMinutes(2);

    /// <summary>幂等记录保留时长，过期后同一幂等键视为新请求</summary>
    public TimeSpan Retention { get; set; } = TimeSpan.FromHours(24);
}
