using Kmic.BuildingBlocks.Domain.Entities;
using Kmic.BuildingBlocks.Domain.Identifiers;
using Kmic.BuildingBlocks.Domain.Results;

namespace Kmic.BuildingBlocks.Application.Querying;

/// <summary>按 ID 查找实体，不存在、已删除或越权均返回同一 NotFound</summary>
public interface IEntityFinder
{
    /// <summary>按 ID 查找，不存在或无权时返回 <paramref name="notFound" /></summary>
    Task<Result<TEntity>> FindByIdOrNotFoundAsync<TEntity, TId>(
        IQueryable<TEntity> query, TId id, Error notFound, CancellationToken cancellationToken)
        where TEntity : Entity<TId>
        where TId : struct, IStronglyTypedId;
}
