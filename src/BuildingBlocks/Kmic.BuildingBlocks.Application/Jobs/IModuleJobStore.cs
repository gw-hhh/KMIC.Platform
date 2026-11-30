using Kmic.BuildingBlocks.Domain.Identifiers;

namespace Kmic.BuildingBlocks.Application.Jobs;

public interface IModuleJobStore
{
    string Module { get; }

    /// <summary>按提交时间倒序分页获取作业，时间相同时按 ID 倒序</summary>
    Task<IReadOnlyList<JobView>> ListAsync(JobFilter filter, JobPosition? after, int take, CancellationToken ct);

    /// <summary>按 ID 获取作业详情，不存在时返回 null</summary>
    Task<JobView?> FindAsync(Guid id, CancellationToken ct);

    /// <summary>请求取消指定作业</summary>
    /// <remarks>若作业已处于终态或不存在，返回 false。</remarks>
    Task<bool> RequestCancelAsync(Guid id, UserId by, CancellationToken ct);
}
