using Kmic.BuildingBlocks.Domain.Results;

namespace Kmic.BuildingBlocks.Application.Jobs;

/// <summary>后台作业提交入口，仅限命令处理器内调用以同事务入队</summary>
public interface IBackgroundJobs
{
    /// <summary>将后台作业入队，超出用户并发上限时返回 Common.TooManyJobs</summary>
    Task<Result<JobAccepted>> EnqueueAsync(IBackgroundJob job, CancellationToken ct);
}
