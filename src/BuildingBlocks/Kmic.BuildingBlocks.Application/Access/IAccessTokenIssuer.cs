using Kmic.BuildingBlocks.Domain.Identifiers;

namespace Kmic.BuildingBlocks.Application.Access;

/// <summary>访问令牌签发器，令牌仅承载身份，不含权限与数据范围</summary>
public interface IAccessTokenIssuer
{
    /// <summary>签发访问令牌，<paramref name="lifetime"/> 为空时使用系统默认值</summary>
    AccessToken Issue(UserId user, SessionId session, RoleId role, string clientType, DateTimeOffset now, TimeSpan? lifetime = null);
}
