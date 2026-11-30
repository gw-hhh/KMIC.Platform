using Kmic.BuildingBlocks.Domain.Results;

namespace Kmic.BuildingBlocks.Application.Jobs;

/// <summary>后台作业提交入口</summary>
/// <remarks>仅可在命令处理器中调用，以保证作业入队与业务数据在同一事务中提交。</remarks>
public interface IBackgroundJobs
{
    /// <summary>将后台作业加入队列</summary>
    /// <remarks>当同用户同类作业数达到并发上限时，返回 Common.TooManyJobs。</remarks>
    Task<Result<JobAccepted>> EnqueueAsync(IBackgroundJob job, CancellationToken ct);
}
