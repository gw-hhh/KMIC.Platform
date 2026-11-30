using Kmic.BuildingBlocks.Application.Messaging;
using Kmic.BuildingBlocks.Domain.Results;

namespace Kmic.BuildingBlocks.Application.Jobs;

/// <summary>作业执行时的进度、检查点与批次提交上下文</summary>
public interface IJobContext
{
    Guid JobId { get; }

    /// <summary>作业取消原因，未被取消时为 null</summary>
    JobCancellationReason? CancellationReason { get; }

    /// <summary>获取上次提交保存的检查点，首次执行时为 null</summary>
    T? GetCheckpoint<T>()
        where T : class;

    /// <summary>上报执行进度</summary>
    /// <remarks>执行期按限流频率（最高每秒一次）独立写入进度表，不与业务事务绑定。</remarks>
    ValueTask ReportProgressAsync(long done, long? total = null, string? message = null);

    /// <summary>分批发送有返回值命令，使业务数据、新检查点与进度在同一事务中原子提交</summary>
    /// <remarks>若返回提交结果未知错误，禁止在同一轮执行中重试当前批次，应直接返回失败以免重复执行产生脏数据。</remarks>
    ValueTask<Result<TResponse>> SendBatchAsync<TResponse>(ICommand<TResponse> command, object checkpoint, long done);

    /// <summary>分批发送无返回值命令，使业务数据、新检查点与进度在同一事务中原子提交</summary>
    /// <remarks>若返回提交结果未知错误，禁止在同一轮执行中重试当前批次，应直接返回失败以免重复执行产生脏数据。</remarks>
    ValueTask<Result> SendBatchAsync(ICommand command, object checkpoint, long done);
}
