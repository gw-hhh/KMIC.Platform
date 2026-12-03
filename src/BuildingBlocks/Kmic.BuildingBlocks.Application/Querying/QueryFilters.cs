namespace Kmic.BuildingBlocks.Application.Querying;

public static class QueryFilters
{
    /// <summary>软删除过滤器，需查已删数据时用 IgnoreQueryFilters 单独禁用</summary>
    public const string SoftDelete = nameof(SoftDelete);

    /// <summary>数据权限过滤器，仅限用 WithoutDataScope() 禁用</summary>
    public const string DataScope = nameof(DataScope);
}
