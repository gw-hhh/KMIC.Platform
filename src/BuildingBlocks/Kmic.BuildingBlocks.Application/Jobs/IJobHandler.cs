using Kmic.BuildingBlocks.Domain.Results;

namespace Kmic.BuildingBlocks.Application.Jobs;

/// <summary>后台作业处理器</summary>
/// <remarks>外层不持有数据库事务，处理器须通过 ISender 发送查询与命令，或通过 <see cref="IJobContext.SendBatchAsync"/> 分批提交。</remarks>
public interface IJobHandler<in TJob>
    where TJob : IBackgroundJob
{
    Task<Result<JobOutcome>> ExecuteAsync(TJob job, IJobContext context, CancellationToken ct);
}
