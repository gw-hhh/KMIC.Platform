using Kmic.BuildingBlocks.Domain.Identifiers;
using Kmic.Identity.Domain.Sessions;

namespace Kmic.Identity.Application.Authentication.MySessions;

/// <summary>本人登录会话及设备信息</summary>
public sealed record MySessionItem(SessionId Id, ClientType ClientType, string? DeviceName, string? LoginIp, DateTimeOffset CreatedAt, DateTimeOffset LastRefreshedAt, bool IsCurrent);
