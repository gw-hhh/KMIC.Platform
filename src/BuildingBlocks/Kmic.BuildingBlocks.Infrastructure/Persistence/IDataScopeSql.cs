namespace Kmic.BuildingBlocks.Infrastructure.Persistence;

/// <summary>手写 SQL 数据范围条件生成器</summary>
/// <remarks>仅处理所有人与组织维度，其余可见性由业务 SQL 补充</remarks>
public interface IDataScopeSql
{
    /// <summary>生成 WHERE 子句用的数据范围 SQL 过滤条件</summary>
    /// <param name="ownerColumn">所有者列名（支持“列”或“别名.列”，无则传 null）</param>
    /// <param name="orgUnitColumn">所属组织列名（格式同上，无则传 null）</param>
    FormattableString Condition(string scopeObject, string? ownerColumn, string? orgUnitColumn);
}
