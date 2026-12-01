using Kmic.BuildingBlocks.Domain.Identifiers;

namespace Kmic.BuildingBlocks.Domain.Entities;

/// <summary>标识数据归属特定组织单元</summary>
/// <remarks>未同时实现 IHasOwner 时，“仅本人”数据权限无法访问</remarks>
public interface IHasOrgUnit
{
    /// <summary>所属组织单元 ID</summary>
    OrgUnitId OrgUnitId { get; }
}
