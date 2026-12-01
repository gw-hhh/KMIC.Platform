namespace Kmic.BuildingBlocks.Infrastructure.Pipeline;

public sealed class IdempotencyOptions
{
    public const string Section = "Kmic:Idempotency";

    /// <summary>处理中记录的租约时长（崩溃后须待过期才可接管）</summary>
    public TimeSpan LeaseDuration { get; set; } = TimeSpan.FromMinutes(2);

    /// <summary>幂等记录保留时长，过期后同一幂等键视为新请求</summary>
    public TimeSpan Retention { get; set; } = TimeSpan.FromHours(24);
}
