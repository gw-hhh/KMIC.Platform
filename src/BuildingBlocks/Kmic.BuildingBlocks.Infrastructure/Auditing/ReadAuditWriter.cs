using Kmic.BuildingBlocks.Application.Integration;
using Kmic.BuildingBlocks.Application.UseCases;
using Kmic.BuildingBlocks.Contracts.Auditing;
using Kmic.BuildingBlocks.Infrastructure.Messaging;
using Kmic.BuildingBlocks.Infrastructure.Pipeline;

namespace Kmic.BuildingBlocks.Infrastructure.Auditing;

// 在独立事务中将审计事件写入 Outbox，供敏感查询与后台作业结束时复用
internal sealed class ReadAuditWriter(AuditRecorder recorder, IntegrationMessageCatalog messages, ModuleWriteContexts contexts, OutboxWriter outbox)
{
    public Task WriteAsync(UseCase useCase, CancellationToken ct) =>
        WriteAsync(recorder.BuildForRead(useCase), useCase.Module, ct);

    public async Task WriteAsync(AuditRecorded audit, string module, CancellationToken ct)
    {
        var context = contexts.Get(module);
        await using var transaction = await context.Database.BeginTransactionAsync(ct);
        // 敏感查询与作业结算不走命令工作单元，此处显式打开 SaveGate 才能写入 Outbox
        using (context.Services.SaveGate.Open())
        {
            await outbox.WriteAsync(context, module, [new PendingMessage(audit, messages.Describe(typeof(AuditRecorded)))], ct);
        }

        await CommandCommit.CommitAsync(transaction);
    }
}
