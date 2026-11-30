using Kmic.BuildingBlocks.Domain.Entities;
using Kmic.BuildingBlocks.Domain.Identifiers;
using Kmic.BuildingBlocks.Domain.Results;

namespace Kmic.BuildingBlocks.Application.Querying;

/// <summary>查询处理器专用的按 ID 查找器</summary>
/// <remarks>记录不存在、已软删除或超出当前用户数据权限范围时，统一返回同一个 NotFound 错误以防止越权探测。</remarks>
public interface IEntityFinder
{
    /// <summary>按 ID 查找实体，不存在或无权访问时返回 <paramref name="notFound" /></summary>
    Task<Result<TEntity>> FindByIdOrNotFoundAsync<TEntity, TId>(
        IQueryable<TEntity> query, TId id, Error notFound, CancellationToken cancellationToken)
        where TEntity : Entity<TId>
        where TId : struct, IStronglyTypedId;
}
