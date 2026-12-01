using Kmic.Identity.Domain.Roles;

namespace Kmic.Identity.Application.Authorization.Explain;

/// <summary>数据范围及其来源；除“全部”外，本人负责的数据始终可见</summary>
/// <param name="LevelOverridden">是否由角色针对该范围对象单独覆盖</param>
/// <param name="Anchors">组织范围起点，无起点时为空集合</param>
/// <param name="AnchorsFromGrant">锚点是否来自用户角色授予</param>
/// <param name="OrgUnitCount">可见组织单元数，“本人”与“全部”时为空</param>
public sealed record DataScopeExplanation(
    string ScopeObject,
    string DisplayName,
    RoleScopeLevel Level,
    bool LevelOverridden,
    IReadOnlyList<ExplainedOrgUnit> Anchors,
    bool AnchorsFromGrant,
    int? OrgUnitCount);
