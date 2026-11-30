using Kmic.BuildingBlocks.Domain.Entities;

namespace Kmic.BuildingBlocks.Application.Auditing;

/// <summary>业务状态流转历史查询</summary>
/// <remarks>本接口不校验权限，调用方须先确认当前用户有权访问目标实体。</remarks>
public interface IStateHistoryQuery
{
    /// <summary>按时间顺序查询实体的全部状态流转记录</summary>
    Task<IReadOnlyList<StateHistoryItem>> GetAsync<TAggregate>(Guid aggregateId, CancellationToken ct)
        where TAggregate : IAggregateRoot;
}
