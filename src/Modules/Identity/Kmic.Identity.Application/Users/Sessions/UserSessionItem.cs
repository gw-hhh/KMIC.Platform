using Kmic.BuildingBlocks.Domain.Identifiers;
using Kmic.Identity.Domain.Sessions;

namespace Kmic.Identity.Application.Users.Sessions;

/// <summary>用户的一个有效会话</summary>
/// <param name="ImpersonatorUserId">仅模拟会话有值，普通会话为空</param>
public sealed record UserSessionItem(
    SessionId Id,
    UserId UserId,
    UserId? ImpersonatorUserId,
    ClientType ClientType,
    string? DeviceName,
    string? LoginIp,
    DateTimeOffset CreatedAt,
    DateTimeOffset LastRefreshedAt,
    DateTimeOffset RefreshExpiresAt);
