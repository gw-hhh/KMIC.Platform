using Kmic.BuildingBlocks.Application.Execution;
using Kmic.BuildingBlocks.Application.Scheduling;
using Kmic.BuildingBlocks.Infrastructure.Messaging;
using Kmic.BuildingBlocks.Infrastructure.Persistence;
using Kmic.BuildingBlocks.Infrastructure.Scheduling;
using Microsoft.Extensions.Options;

namespace Kmic.BuildingBlocks.Infrastructure.Cleanup;

// 每日清理已过补投窗口的 Outbox 与 Inbox
// Inbox 凭证须待来源 Outbox 删除后再清，以保留补投幂等依据
internal sealed class PurgeMessagesTask(ModuleFrameworkTables tables, DataSources dataSources, IOptions<PurgeOptions> options) : IFrameworkTask
{
    public string Name => "Framework.PurgeMessages";

    public string Cron => "0 0 3 * * ?";

    public string DisplayName => "清理已投递和已处理的消息";

    public async Task<ScheduledJobOutcome> ExecuteAsync(CancellationToken ct)
    {
        var database = dataSources.Transactions(CallOrigin.ScheduledJob);
        var window = new Dictionary<string, object>(StringComparer.Ordinal) { ["window"] = options.Value.RedeliveryWindow };

        // 先清 Outbox，使刚删来源的 Inbox 凭证本次即可清理
        long outbox = 0;
        foreach (var module in tables.Modules)
        {
            // 附加 OccurredAt 条件以命中 (Status, OccurredAt) 索引
            outbox += await BatchDelete.RunAsync(
                database,
                tables.For(module).Outbox,
                $"""
                t."Status" = {MessageStatus.Done}
                AND t."OccurredAt" < clock_timestamp() - @window AND t."DeliveredAt" < clock_timestamp() - @window
                """,
                window,
                options.Value.BatchSize,
                ct);
        }

        // 仅清理已注册来源模块的 Inbox，未注册来源的凭证予以保留
        long inbox = 0;
        foreach (var module in tables.Modules)
        {
            foreach (var source in tables.Modules)
            {
                inbox += await BatchDelete.RunAsync(
                    database,
                    tables.For(module).Inbox,
                    $"""
                    t."Status" = {MessageStatus.Done} AND t."SourceModule" = @source AND t."ReceivedAt" < clock_timestamp() - @window
                    AND NOT EXISTS (SELECT 1 FROM {tables.For(source).Outbox} o WHERE o."Id" = t."MessageId")
                    """,
                    new Dictionary<string, object>(window, StringComparer.Ordinal) { ["source"] = source },
                    options.Value.BatchSize,
                    ct);
            }
        }

        return new ScheduledJobOutcome(checked((int)(outbox + inbox)), $"Outbox {outbox} 条，Inbox {inbox} 条");
    }
}
