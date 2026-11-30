using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kmic.BuildingBlocks.Infrastructure.Persistence;

/// <summary>数据权限配置扩展</summary>
/// <remarks>实现 <c>IHasOwner</c> 或 <c>IHasOrgUnit</c> 的聚合根须显式调用 <see cref="HasDataScope{TEntity}"/> 或 <see cref="HasNoDataScope{TEntity}"/>。</remarks>
public static class DataScopeEntityTypeBuilderExtensions
{
    /// <summary>启用按数据权限范围过滤</summary>
    public static void HasDataScope<TEntity>(this EntityTypeBuilder<TEntity> builder, string scopeObject)
        where TEntity : class
    {
        ArgumentNullException.ThrowIfNull(builder);
        ArgumentException.ThrowIfNullOrWhiteSpace(scopeObject);
        builder.Metadata.SetAnnotation(ModelAnnotations.DataScope, scopeObject);
    }

    /// <summary>显式禁用数据权限过滤并说明原因</summary>
    public static void HasNoDataScope<TEntity>(this EntityTypeBuilder<TEntity> builder, string reason)
        where TEntity : class
    {
        ArgumentNullException.ThrowIfNull(builder);
        ArgumentException.ThrowIfNullOrWhiteSpace(reason);
        builder.Metadata.SetAnnotation(ModelAnnotations.NoDataScope, reason);
    }
}
