using Kmic.BuildingBlocks.Domain.Entities;
using Kmic.BuildingBlocks.Domain.Identifiers;

namespace Kmic.Identity.Domain.Sessions;

/// <summary>会话聚合，作废后请求立即被拒绝，无需等待访问令牌过期</summary>
public sealed class Session : AggregateRoot<SessionId>
{
    private readonly List<RefreshToken> _refreshTokens = [];

    private Session(SessionId id, UserId userId, RoleId currentRoleId, ClientType clientType, string? deviceName, string? loginIp)
        : base(id)
    {
        UserId = userId;
        CurrentRoleId = currentRoleId;
        ClientType = clientType;
        DeviceName = deviceName;
        LoginIp = loginIp;
    }

    /// <summary>
    /// 用户；模拟会话里是被模拟的人
    /// </summary>
    public UserId UserId { get; private set; }

    /// <summary>
    /// 当前角色
    /// </summary>
    public RoleId CurrentRoleId { get; private set; }

    /// <summary>
    /// 客户端类型
    /// </summary>
    public ClientType ClientType { get; private set; }

    /// <summary>
    /// 登录时的 User-Agent
    /// </summary>
    public string? DeviceName { get; private set; }

    /// <summary>
    /// 登录时的客户端 IP
    /// </summary>
    public string? LoginIp { get; private set; }

    /// <summary>
    /// 状态
    /// </summary>
    public SessionStatus Status { get; private set; } = SessionStatus.Active;

    /// <summary>
    /// 作废原因
    /// </summary>
    public RevokeReason? RevokedReason { get; private set; }

    /// <summary>
    /// 作废时间
    /// </summary>
    public DateTimeOffset? RevokedAt { get; private set; }

    /// <summary>
    /// 最近一次刷新的时间，只在刷新时更新，不在每个请求更新
    /// </summary>
    public DateTimeOffset LastRefreshedAt { get; private set; }

    /// <summary>
    /// 刷新令牌或模拟会话到期时间
    /// </summary>
    /// <remarks>
    /// 模拟会话里是会话到期时间
    /// </remarks>
    public DateTimeOffset RefreshExpiresAt { get; private set; }

    /// <summary>
    /// 绝对上限：无论怎样刷新，会话最晚在这个时间失效
    /// </summary>
    public DateTimeOffset AbsoluteExpiresAt { get; private set; }

    /// <summary>
    /// 模拟身份时的实际操作人；普通会话为空
    /// </summary>
    public UserId? ImpersonatorUserId { get; private set; }

    /// <summary>
    /// 模拟会话是否允许修改数据，创建时确定，会话期间不变
    /// </summary>
    public bool ImpersonationAllowsWrite { get; private set; }

    /// <summary>
    /// 开始模拟的原因
    /// </summary>
    public string? ImpersonationReason { get; private set; }

    /// <summary>
    /// 刷新令牌；模拟会话没有
    /// </summary>
    public IReadOnlyList<RefreshToken> RefreshTokens => _refreshTokens;

    /// <summary>
    /// 是否模拟会话
    /// </summary>
    public bool IsImpersonation => ImpersonatorUserId is not null;

    /// <summary>创建普通会话，并保存首个刷新令牌哈希</summary>
    public static Session Start(
        UserId userId,
        RoleId roleId,
        ClientType clientType,
        string? deviceName,
        string? loginIp,
        string refreshTokenHash,
        DateTimeOffset now,
        TimeSpan refreshLifetime,
        TimeSpan absoluteLifetime)
    {
        ArgumentNullException.ThrowIfNull(clientType);
        ArgumentNullException.ThrowIfNull(refreshTokenHash);

        var absolute = now + absoluteLifetime;
        var refreshExpires = Earlier(now + refreshLifetime, absolute);
        var session = new Session(SessionId.New(), userId, roleId, clientType, deviceName, loginIp)
        {
            LastRefreshedAt = now,
            RefreshExpiresAt = refreshExpires,
            AbsoluteExpiresAt = absolute,
        };
        session._refreshTokens.Add(RefreshToken.Create(refreshTokenHash, now, refreshExpires));
        return session;
    }

    /// <summary>创建模拟会话，不签发刷新令牌，按指定时长到期</summary>
    public static Session StartImpersonation(
        UserId targetUserId,
        RoleId roleId,
        UserId impersonatorUserId,
        bool allowsWrite,
        string reason,
        ClientType clientType,
        string? deviceName,
        string? loginIp,
        DateTimeOffset now,
        TimeSpan lifetime)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(reason);
        ArgumentNullException.ThrowIfNull(clientType);

        var expires = now + lifetime;
        return new Session(SessionId.New(), targetUserId, roleId, clientType, deviceName, loginIp)
        {
            LastRefreshedAt = now,
            RefreshExpiresAt = expires,
            AbsoluteExpiresAt = expires,
            ImpersonatorUserId = impersonatorUserId,
            ImpersonationAllowsWrite = allowsWrite,
            ImpersonationReason = reason.Trim(),
        };
    }

    public bool IsUsable(DateTimeOffset now) => Status == SessionStatus.Active && now < AbsoluteExpiresAt;

    /// <summary>使用刷新令牌轮换签发新令牌，超出宽限期重用旧令牌会作废整个会话</summary>
    public Rotation Rotate(string presentedHash, string newHash, DateTimeOffset now, TimeSpan refreshLifetime, TimeSpan grace)
    {
        ArgumentNullException.ThrowIfNull(presentedHash);
        ArgumentNullException.ThrowIfNull(newHash);

        var presented = _refreshTokens.Find(t => string.Equals(t.TokenHash, presentedHash, StringComparison.Ordinal));
        if (presented is null || IsImpersonation || !IsUsable(now) || now >= presented.ExpiresAt)
        {
            return Rotation.Invalid();
        }

        var current = presented;
        if (!presented.IsCurrent)
        {
            // 超出宽限期仍收到已使用旧令牌，按重放攻击处理并立即吊销整条会话
            if (now - presented.UsedAt!.Value > grace)
            {
                Revoke(RevokeReason.RefreshTokenReused, now);
                return Rotation.Reused();
            }

            // 宽限期内允许并发刷新或弱网重试，顺延当前有效令牌继续轮换
            current = _refreshTokens.Find(t => t.IsCurrent);
            if (current is null)
            {
                return Rotation.Invalid();
            }
        }

        var expires = Earlier(now + refreshLifetime, AbsoluteExpiresAt);
        var replacement = RefreshToken.Create(newHash, now, expires);
        current.MarkUsed(now, replacement.Id);
        _refreshTokens.Add(replacement);
        LastRefreshedAt = now;
        RefreshExpiresAt = expires;
        return Rotation.Rotated(replacement);
    }

    /// <summary>核实旧刷新令牌在宽限期外被重用时作废会话，本次触发作废返回 true</summary>
    public bool RevokeIfReused(string presentedHash, DateTimeOffset now, TimeSpan grace)
    {
        ArgumentNullException.ThrowIfNull(presentedHash);

        // 用于在独立事务中二次核实并落库吊销，避免随外层失败的刷新事务一起回滚
        var presented = _refreshTokens.Find(t => string.Equals(t.TokenHash, presentedHash, StringComparison.Ordinal));
        if (presented is null || presented.IsCurrent || !IsUsable(now) || now - presented.UsedAt!.Value <= grace)
        {
            return false;
        }

        Revoke(RevokeReason.RefreshTokenReused, now);
        return true;
    }

    public void SwitchRole(RoleId roleId) => CurrentRoleId = roleId;

    /// <summary>作废会话，已作废时保留首次作废原因与时间</summary>
    public void Revoke(RevokeReason reason, DateTimeOffset now)
    {
        ArgumentNullException.ThrowIfNull(reason);

        // 幂等保留首次作废信息，防止后续级联清理覆盖真实诱因
        if (Status == SessionStatus.Revoked)
        {
            return;
        }

        Status = SessionStatus.Revoked;
        RevokedReason = reason;
        RevokedAt = now;
    }

    private static DateTimeOffset Earlier(DateTimeOffset a, DateTimeOffset b) => a <= b ? a : b;
}
