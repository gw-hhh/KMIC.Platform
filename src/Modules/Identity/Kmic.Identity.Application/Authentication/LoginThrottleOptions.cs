namespace Kmic.Identity.Application.Authentication;

/// <summary>登录失败等待与锁定策略配置</summary>
public sealed class LoginThrottleOptions
{
    public const string Section = "Identity:LoginThrottle";

    /// <summary>免限流失败次数</summary>
    public int FreeFailures { get; init; } = 2;

    /// <summary>超出免限流次数后的逐次退避时长</summary>
    public IReadOnlyList<TimeSpan> Waits { get; init; } = [TimeSpan.FromSeconds(30), TimeSpan.FromMinutes(1), TimeSpan.FromMinutes(2), TimeSpan.FromMinutes(5)];

    /// <summary>触发锁定的连续失败次数</summary>
    public int LockAfterFailures { get; init; } = 10;

    /// <summary>首次锁定时长</summary>
    public TimeSpan FirstLock { get; init; } = TimeSpan.FromMinutes(30);

    /// <summary>解锁后再次触发锁定的新增失败次数</summary>
    public int RelockEveryFailures { get; init; } = 5;

    /// <summary>重复锁定的时长上限，每次锁定翻倍递增</summary>
    public TimeSpan MaxLock { get; init; } = TimeSpan.FromHours(24);

    /// <summary>失败计数保留时长，期间无新增失败则自动重置</summary>
    public TimeSpan ResetAfter { get; init; } = TimeSpan.FromHours(24);
}
