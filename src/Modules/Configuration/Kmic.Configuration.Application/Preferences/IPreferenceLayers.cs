using Kmic.BuildingBlocks.Domain.Identifiers;

namespace Kmic.Configuration.Application.Preferences;

/// <summary>读取用户的分层偏好；系统层与角色层走缓存，用户层直接查库</summary>
public interface IPreferenceLayers
{
    /// <summary>获取三层偏好值；userId 空时不读用户层，roleId 空时只读系统层</summary>
    Task<LayeredPreferences> GetAsync(UserId? userId, RoleId? roleId, CancellationToken ct);
}
