using Kmic.BuildingBlocks.Domain.Identifiers;

namespace Kmic.BuildingBlocks.Application.Access;

/// <summary>访问上下文加载器，由 Identity 模块实现</summary>
public interface IAccessContextLoader
{
    /// <summary>为已认证请求加载访问上下文</summary>
    Task<AccessLoadResult> LoadForRequestAsync(UserId user, SessionId session, RoleId role, CancellationToken ct);

    /// <summary>为后台作业加载访问上下文，用户不可用或角色失效时返回 null</summary>
    Task<IAccessContext?> LoadForJobAsync(UserId user, RoleId role, CancellationToken ct);
}
