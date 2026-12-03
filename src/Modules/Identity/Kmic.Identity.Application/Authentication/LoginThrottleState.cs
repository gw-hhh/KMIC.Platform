namespace Kmic.Identity.Application.Authentication;

/// <summary>登录名失败计数与锁定状态</summary>
/// <param name="NextAllowedAt">允许下次尝试时间，无限流时为空</param>
/// <param name="LockedUntil">锁定截止时间，未锁定时为空</param>
public sealed record LoginThrottleState(int FailureCount, int LockLevel, DateTimeOffset? NextAllowedAt, DateTimeOffset? LockedUntil, DateTimeOffset LastFailedAt);
