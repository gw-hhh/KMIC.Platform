using Microsoft.EntityFrameworkCore;

namespace Kmic.BuildingBlocks.Application.Querying;

public static class QueryableExtensions
{
    /// <summary>跳过数据权限过滤，软删除过滤仍保持生效</summary>
    /// <remarks>调用此方法的处理器须标注 [BypassesDataScope] 并写明豁免原因。</remarks>
    public static IQueryable<T> WithoutDataScope<T>(this IQueryable<T> query)
        where T : class
    {
        ArgumentNullException.ThrowIfNull(query);
        return query.IgnoreQueryFilters([QueryFilters.DataScope]);
    }
}
