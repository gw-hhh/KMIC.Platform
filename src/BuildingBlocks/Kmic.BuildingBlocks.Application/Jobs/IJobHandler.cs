using Kmic.BuildingBlocks.Domain.Results;

namespace Kmic.BuildingBlocks.Application.Jobs;

/// <summary>后台作业处理器</summary>
/// <remarks>外层无数据库事务，须通过 ISender 或 <see cref="IJobContext.SendBatchAsync"/> 提交</remarks>
public interface IJobHandler<in TJob>
    where TJob : IBackgroundJob
{
    Task<Result<JobOutcome>> ExecuteAsync(TJob job, IJobContext context, CancellationToken ct);
}
