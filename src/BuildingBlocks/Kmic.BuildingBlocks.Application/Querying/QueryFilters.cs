namespace Kmic.BuildingBlocks.Application.Querying;

public static class QueryFilters
{
    /// <summary>软删除过滤器</summary>
    /// <remarks>回收站等需要查询已删除数据的场景，可通过 IgnoreQueryFilters([QueryFilters.SoftDelete]) 单独禁用。</remarks>
    public const string SoftDelete = nameof(SoftDelete);

    /// <summary>数据权限过滤器，仅允许通过 WithoutDataScope() 显式禁用</summary>
    public const string DataScope = nameof(DataScope);
}
