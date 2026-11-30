using System.Data;
using System.Diagnostics;
using System.Text.Json;
using Kmic.BuildingBlocks.Application.Access;
using Kmic.BuildingBlocks.Application.Behaviors;
using Kmic.BuildingBlocks.Application.Execution;
using Kmic.BuildingBlocks.Application.Jobs;
using Kmic.BuildingBlocks.Application.Messaging;
using Kmic.BuildingBlocks.Application.Serialization;
using Kmic.BuildingBlocks.Domain.Errors;
using Kmic.BuildingBlocks.Domain.Results;
using Kmic.BuildingBlocks.Infrastructure.Pipeline;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Kmic.BuildingBlocks.Infrastructure.Jobs;

// 单次作业执行的进度、检查点与批次提交上下文
internal sealed class JobContext(
    JobStore store,
    IExecutionScopeFactory scopes,
    JobOptions options,
    string module,
    ClaimedJob job,
    Guid token,
    ICurrentUser user,
    IAccessContext? access,
    CancellationTokenSource stop) : IJobContext
{
    private string? _checkpoint = job.Checkpoint;
    private long _lastProgress = long.MinValue;

    public Guid JobId => job.Id;

    public JobCancellationReason? CancellationReason { get; private set; }

    // 占用已被其他执行器接管，立即中止本地执行并不再写入任何结果
    public bool TakenOver { get; private set; }

    // 批次提交结果未知时立即中止，避免重复提交；后续由领取流程按是否支持续跑决定恢复策略
    public bool OutcomeUnknown { get; private set; }

    public T? GetCheckpoint<T>()
        where T : class =>
        _checkpoint is null ? null : JsonSerializer.Deserialize<T>(_checkpoint, KmicJsonOptions.Stored);

    public async ValueTask ReportProgressAsync(long done, long? total = null, string? message = null)
    {
        // 按真实物理耗时节流写库，避免测试固定注入时钟导致进度汇报被跳过
        var now = TimeProvider.System.GetTimestamp();
        if (_lastProgress != long.MinValue && TimeProvider.System.GetElapsedTime(_lastProgress, now) < options.ProgressInterval)
        {
            return;
        }

        _lastProgress = now;
        if (!await store.ReportProgressAsync(module, job.Id, token, done, total, message, stop.Token))
        {
            LoseOwnership();
        }
    }

    public async ValueTask<Result<TResponse>> SendBatchAsync<TResponse>(ICommand<TResponse> command, object checkpoint, long done)
    {
        ArgumentNullException.ThrowIfNull(command);
        using var span = StartBatchSpan(done);
        var (scope, json) = Prepare(checkpoint, done);
        await using (scope)
        {
            return Settle(await scope.ServiceProvider.GetRequiredService<ISender>().SendAsync(command, stop.Token), json);
        }
    }

    public async ValueTask<Result> SendBatchAsync(ICommand command, object checkpoint, long done)
    {
        ArgumentNullException.ThrowIfNull(command);
        using var span = StartBatchSpan(done);
        var (scope, json) = Prepare(checkpoint, done);
        await using (scope)
        {
            return Settle(await scope.ServiceProvider.GetRequiredService<ISender>().SendAsync(command, stop.Token), json);
        }
    }

    // 供框架内置作业使用的单页写入入口，将业务数据与检查点放在同一事务中原子提交
    public async ValueTask<Result> WritePageAsync(Func<IServiceProvider, CancellationToken, Task> write, object checkpoint, long done)
    {
        ArgumentNullException.ThrowIfNull(write);
        ArgumentNullException.ThrowIfNull(checkpoint);

        using var span = StartBatchSpan(done);
        var json = JsonSerializer.Serialize(checkpoint, checkpoint.GetType(), KmicJsonOptions.Stored);
        await using var scope = scopes.CreateScope(CallOrigin.BackgroundJob, user, access);
        var db = scope.ServiceProvider.GetRequiredService<ModuleWriteContexts>().Get(module);
        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.ReadCommitted, stop.Token);
        try
        {
            await write(scope.ServiceProvider, stop.Token);
            if (!await store.SaveCheckpointAsync(db, module, job.Id, token, json, done, stop.Token))
            {
                LoseOwnership();
                return CommonErrors.RequestInProgress;
            }

            await CommandCommit.CommitAsync(transaction);
        }
        catch (CommitOutcomeUnknownException)
        {
            OutcomeUnknown = true;
            await stop.CancelAsync();
            return CommonErrors.ResultUnknown;
        }

        _checkpoint = json;
        return Result.Success();
    }

    public void Cancel(JobCancellationReason reason)
    {
        CancellationReason ??= reason;
        stop.Cancel();
    }

    public void LoseOwnership()
    {
        TakenOver = true;
        stop.Cancel();
    }

    // 每个批次创建独立子 span，挂载于本次作业执行的根 span 下
    private static Activity? StartBatchSpan(long done) => KmicActivities.Messaging.StartActivity("job batch")?.SetTag("kmic.job.done", done);

    private (AsyncServiceScope Scope, string Checkpoint) Prepare(object checkpoint, long done)
    {
        ArgumentNullException.ThrowIfNull(checkpoint);
        var json = JsonSerializer.Serialize(checkpoint, checkpoint.GetType(), KmicJsonOptions.Stored);
        var scope = scopes.CreateScope(CallOrigin.BackgroundJob, user, access);
        scope.ServiceProvider.GetRequiredService<CommandTransaction>().BeforeCommit(async (db, _, ct) =>
        {
            // 提交业务变更前校验占用并持久化检查点；若已被其他执行器接管则中止提交
            if (await store.SaveCheckpointAsync(db, module, job.Id, token, json, done, ct))
            {
                return null;
            }

            TakenOver = true;
            return CommonErrors.RequestInProgress;
        });
        return (scope, json);
    }

    private TResult Settle<TResult>(TResult result, string checkpoint)
        where TResult : Result
    {
        if (result.IsSuccess)
        {
            _checkpoint = checkpoint;
        }
        else if (TakenOver)
        {
            stop.Cancel();
        }
        else if (string.Equals(result.Error.Code, CommonErrors.ResultUnknown.Code, StringComparison.Ordinal))
        {
            OutcomeUnknown = true;
            stop.Cancel();
        }

        return result;
    }
}
