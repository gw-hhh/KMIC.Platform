using Kmic.BuildingBlocks.Domain.Identifiers;

namespace Kmic.BuildingBlocks.Application.Access;

public interface IOrgHierarchy
{
    long Version { get; }

    /// <summary>判断指定组织是否存在，包含已停用组织</summary>
    bool Exists(OrgUnitId id);

    /// <summary>返回指定组织及全部下级组织，包含已停用下级</summary>
    IReadOnlySet<OrgUnitId> SelfAndDescendants(OrgUnitId id);

    /// <summary>按由近及远的顺序返回全部上级组织</summary>
    IReadOnlyList<OrgUnitId> Ancestors(OrgUnitId id);
}
