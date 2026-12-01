using Kmic.BuildingBlocks.Domain.Identifiers;
using Kmic.BuildingBlocks.Domain.Repositories;

namespace Kmic.Configuration.Domain.Preferences;

public interface IPreferenceRepository : IRepository<PreferenceValue, PreferenceValueId>
{
    /// <summary>读取指定层级偏好值；角色层传 roleId，用户层传 roleId 与 userId</summary>
    Task<PreferenceValue?> FindForUpdateAsync(string key, PreferenceLayer layer, RoleId? roleId, UserId? userId, CancellationToken ct);
}
