using Kmic.BuildingBlocks.Domain.Identifiers;

namespace Kmic.BuildingBlocks.Application.Access;

/// <summary>访问令牌签发器，签发的令牌仅承载身份标识，不包含权限点与数据范围</summary>
public interface IAccessTokenIssuer
{
    /// <summary>签发访问令牌</summary>
    /// <remarks>未指定 <paramref name="lifetime"/> 时使用系统配置默认值。</remarks>
    AccessToken Issue(UserId user, SessionId session, RoleId role, string clientType, DateTimeOffset now, TimeSpan? lifetime = null);
}
