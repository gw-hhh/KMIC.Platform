using System.Data.Common;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Kmic.BuildingBlocks.Application.Behaviors;
using Kmic.BuildingBlocks.Application.Execution;
using Kmic.BuildingBlocks.Application.Integration;
using Kmic.BuildingBlocks.Application.Messaging;
using Kmic.BuildingBlocks.Application.Observability;
using Kmic.BuildingBlocks.Application.Serialization;
using Kmic.BuildingBlocks.Domain.Errors;
using Kmic.BuildingBlocks.Domain.Identifiers;
using Kmic.BuildingBlocks.Domain.Results;
using Kmic.BuildingBlocks.Infrastructure.Persistence;
using Kmic.BuildingBlocks.Infrastructure.Pipeline;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Npgsql;

namespace Kmic.BuildingBlocks.Infrastructure.Messaging;

internal sealed class InboxProcessor(
    ModuleFrameworkTables tables,
    DataSources dataSources,
    SubscriptionCatalog subscriptions,
    FrameworkMetrics metrics,
    IExecutionScopeFactory scopes,
    IOptions<MessagingOptions> options,
    ILogger<InboxProcessor> logger)
{
    private NpgsqlDataSource Database => dataSources.Transactions(CallOrigin.Inbox);

    public async Task<int> ProcessBatchAsync(string module, CancellationToken ct)
    {
        var token = Guid.CreateVersion7();
        var claimed = await ClaimAsync(module, options.Value.InboxBatchSize, token, ct);
        foreach (var message in claimed)
        {
            await ProcessAsync(module, message, token, ct);
        }

        return claimed.Count;
    }

    public async Task<IReadOnlyList<ClaimedInboxMessage>> ClaimAsync(string module, int max, Guid token, CancellationToken ct)
    {
        var own = subscriptions.All.Where(s => string.Equals(s.Module, module, StringComparison.Ordinal)).ToList();
        if (own.Count == 0)
        {
            return [];
        }

        // 仅领取当前实例已注册的订阅消息，未知或新增订阅留待对应版本的实例处理
        // 有序订阅：若同一顺序键存在尚未完成或已进入死信的前置消息，则暂不领取后续消息
        var inbox = tables.For(module).Inbox;
        await using var command = Database.CreateCommand(
            $"""
            WITH c AS (
                SELECT i."Id" FROM {inbox} i
                WHERE i."Subscription" = ANY(@mine)
                  AND ((i."Status" = {MessageStatus.Pending} AND i."NextAttemptAt" <= clock_timestamp())
                    OR (i."Status" = {MessageStatus.Processing} AND i."LeaseUntil" < clock_timestamp()))
                  AND (i."Subscription" <> ALL(@ordered) OR i."OrderingKey" IS NULL OR NOT EXISTS (
                      SELECT 1 FROM {inbox} e
                      WHERE e."Subscription" = i."Subscription" AND e."OrderingKey" = i."OrderingKey"
                        AND e."Status" IN ({MessageStatus.Pending}, {MessageStatus.Processing}, {MessageStatus.Dead}) AND e."Seq" < i."Seq"))
                ORDER BY i."NextAttemptAt"
                LIMIT @max
                FOR UPDATE SKIP LOCKED)
            UPDATE {inbox} m
            SET "Status" = {MessageStatus.Processing}, "LeaseToken" = @token, "LeaseUntil" = clock_timestamp() + @lease, "Attempts" = m."Attempts" + 1
            FROM c WHERE m."Id" = c."Id"
            RETURNING m."Id", m."MessageId", m."Subscription", m."MessageType", m."SchemaVersion", m."Payload"::text, m."Headers"::text,
                m."SourceModule", m."SourceId", m."SourceVersion", m."OccurredAt", m."Attempts"
            """);
        command.Parameters.AddWithValue("mine", own.Select(s => s.Name).Distinct(StringComparer.Ordinal).ToArray());
        command.Parameters.AddWithValue("ordered", own.Where(s => s.IsOrdered).Select(s => s.Name).Distinct(StringComparer.Ordinal).ToArray());
        command.Parameters.AddWithValue("max", max);
        command.Parameters.AddWithValue("token", token);
        command.Parameters.AddWithValue("lease", options.Value.InboxLease);

        await using var reader = await command.ExecuteReaderAsync(ct);
        var claimed = new List<ClaimedInboxMessage>();
        while (await reader.ReadAsync(ct))
        {
            claimed.Add(new ClaimedInboxMessage
            {
                Id = reader.GetGuid(0),
                MessageId = reader.GetGuid(1),
                Subscription = reader.GetString(2),
                MessageType = reader.GetString(3),
                SchemaVersion = reader.GetInt32(4),
                Payload = reader.GetString(5),
                Headers = reader.GetString(6),
                SourceModule = reader.GetString(7),
                SourceId = await reader.GetFieldValueAsync<Guid?>(8, ct),
                SourceVersion = await reader.GetFieldValueAsync<long?>(9, ct),
                OccurredAt = await reader.GetFieldValueAsync<DateTimeOffset>(10, ct),
                Attempts = reader.GetInt32(11),
            });
        }

        return claimed;
    }

    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "单条消息处理异常仅记录为当前消息失败，不中断循环继续处理后续消息")]
    public async Task<InboxResult> ProcessAsync(string module, ClaimedInboxMessage message, Guid token, CancellationToken ct)
    {
        var started = TimeProvider.System.GetTimestamp();
        var result = await HandleAsync(module, message, token, ct);
        metrics.MessageHandled(message.Subscription, result.ToString(), TimeProvider.System.GetElapsedTime(started));
        return result;
    }

    private async Task<InboxResult> HandleAsync(string module, ClaimedInboxMessage message, Guid token, CancellationToken ct)
    {
        if (subscriptions.Find(message.Subscription, message.SchemaVersion) is not { } subscription)
        {
            return await RecordFailureAsync(module, message, token, $"当前实例的订阅 {message.Subscription} 不支持处理版本 {message.SchemaVersion}。", dead: true, null, ct);
        }

        object payload;
        MessageHeaders headers;
        try
        {
            payload = JsonSerializer.Deserialize(message.Payload, subscription.Message.ClrType, KmicJsonOptions.Stored) ?? throw new JsonException("消息载荷反序列化结果为空。");
            headers = JsonSerializer.Deserialize<MessageHeaders>(message.Headers, KmicJsonOptions.Stored) ?? throw new JsonException("消息信封反序列化结果为空。");
        }
        catch (JsonException exception)
        {
            return await RecordFailureAsync(module, message, token, $"消息内容读不出来：{exception.Message}", dead: true, exception, ct);
        }

        var envelope = new MessageEnvelope(
            message.MessageId, message.MessageType, message.SchemaVersion, message.SourceModule, message.OccurredAt,
            message.SourceId, message.SourceVersion, headers.Purged, headers.InitiatorUserId);
        var initiator = headers.InitiatorUserId is { } id ? UserId.From(id) : (UserId?)null;

        using var activity = StartActivity(message, headers);
        await using var scope = scopes.CreateScope(CallOrigin.Inbox, CurrentUser.System(initiator));
        var current = scope.ServiceProvider.GetRequiredService<CurrentInboxMessage>();
        current.MessageId = message.MessageId;
        scope.ServiceProvider.GetRequiredService<CommandTransaction>().BeforeCommit(async (db, _, hookCt) =>
        {
            // 提交业务变更前校验占用并将收件箱置为已完成，若已被接管则标记并中止提交
            if (await MarkProcessedAsync(db, module, message, token, hookCt))
            {
                return null;
            }

            current.TakenOver = true;
            return CommonErrors.RequestInProgress;
        });

        Result result;
        try
        {
            result = await scope.ServiceProvider.GetRequiredService<ISender>().SendAsync(subscription.Map(payload, envelope), ct);
        }
        catch (Exception exception) when (exception is not OperationCanceledException || !ct.IsCancellationRequested)
        {
            return await RecordFailureAsync(module, message, token, exception.Message, dead: false, exception, ct);
        }

        return await RecordResultAsync(module, message, token, result, current, ct);
    }

    private async Task<InboxResult> RecordResultAsync(
        string module, ClaimedInboxMessage message, Guid token, Result result, CurrentInboxMessage current, CancellationToken ct)
    {
        if (result.IsSuccess)
        {
            return InboxResult.Processed;
        }

        if (current.TakenOver)
        {
            return InboxResult.TakenOver;
        }

        // 因容量保护拒绝写入衍生消息时，原消息本身无异常，不计入重试次数且不进入死信
        if (string.Equals(result.Error.Code, CommonErrors.MessagingSuspended.Code, StringComparison.Ordinal))
        {
            return await RecordFailureAsync(module, message, token, $"{result.Error.Code}：{result.Error.Message}", dead: false, null, ct, suspended: true);
        }

        // 暂时性错误按退避策略重试；其余业务错误直接进入死信队列待人工处理
        return await RecordFailureAsync(module, message, token, $"{result.Error.Code}：{result.Error.Message}", dead: !IsRetryable(result.Error), null, ct);
    }

    // 开启独立追踪并关联原始发布请求，便于双向溯源
    private static Activity? StartActivity(ClaimedInboxMessage message, MessageHeaders headers)
    {
        IEnumerable<ActivityLink> links = ActivityContext.TryParse(headers.TraceParent, headers.TraceState, out var origin) ? [new ActivityLink(origin)] : [];
        return KmicActivities.Messaging.StartActivity(
            $"inbox {message.Subscription}",
            ActivityKind.Consumer,
            default(ActivityContext),
            [new("kmic.message.type", message.MessageType), new("kmic.message.id", message.MessageId.ToString()), new("kmic.subscription", message.Subscription)],
            links);
    }

    private static bool IsRetryable(Error error) =>
        error.Type == ErrorType.Unavailable
        || string.Equals(error.Code, CommonErrors.VersionConflict.Code, StringComparison.Ordinal)
        || string.Equals(error.Code, CommonErrors.RequestInProgress.Code, StringComparison.Ordinal);

    private async Task<bool> MarkProcessedAsync(ModuleDbContext db, string module, ClaimedInboxMessage message, Guid token, CancellationToken ct)
    {
        var sql = $"""
            UPDATE {tables.For(module).Inbox} SET "Status" = {MessageStatus.Done}, "ProcessedAt" = clock_timestamp()
            WHERE "Id" = @id AND "Status" = {MessageStatus.Processing} AND "LeaseToken" = @token
            """;
        return await db.Database.ExecuteSqlRawAsync(sql, [new NpgsqlParameter("id", message.Id), new NpgsqlParameter("token", token)], ct) == 1;
    }

    public async Task<InboxResult> RecordFailureAsync(
        string module, ClaimedInboxMessage message, Guid token, string error, bool dead, Exception? exception, CancellationToken ct, bool suspended = false)
    {
        var settings = options.Value;
        dead = !suspended && (dead || message.Attempts >= settings.MaxAttempts);
        var inbox = tables.For(module).Inbox;
        try
        {
            // 准入暂停属于外部容量保护而非消息处理失败，回退已递增的尝试次数并按采样间隔延后重试
            await using var command = Database.CreateCommand(
                $"""
                UPDATE {inbox} SET "Status" = @status, "NextAttemptAt" = clock_timestamp() + @delay, "LeaseUntil" = NULL, "LastError" = @error,
                    "Attempts" = CASE WHEN @suspended THEN GREATEST("Attempts" - 1, 0) ELSE "Attempts" END
                WHERE "Id" = @id AND "Status" = {MessageStatus.Processing} AND "LeaseToken" = @token
                """);
            command.Parameters.AddWithValue("status", dead ? MessageStatus.Dead : MessageStatus.Pending);
            command.Parameters.AddWithValue("delay", suspended ? settings.Admission.SampleInterval : RetrySchedule.Delay(message.Attempts, settings));
            command.Parameters.AddWithValue("suspended", suspended);
            command.Parameters.AddWithValue("error", error.Length > 4000 ? error[..4000] : error);
            command.Parameters.AddWithValue("id", message.Id);
            command.Parameters.AddWithValue("token", token);
            if (await command.ExecuteNonQueryAsync(ct) == 0)
            {
                return await ClassifyAsync(inbox, message, token, ct);
            }
        }
        catch (DbException failure)
        {
            MessagingLog.HandlingOutcomeUnknown(logger, failure, message.MessageId, message.Subscription);
            return InboxResult.Unknown;
        }

        if (dead)
        {
            MessagingLog.HandlingDead(logger, message.MessageId, message.Subscription, message.Attempts, error);
            return InboxResult.Dead;
        }

        MessagingLog.HandlingFailed(logger, exception, message.MessageId, message.Subscription, message.Attempts, error);
        return InboxResult.Failed;
    }

    // 更新失败状态未命中行时重新读取实际状态，不猜测也不重复执行
    private async Task<InboxResult> ClassifyAsync(string inbox, ClaimedInboxMessage message, Guid token, CancellationToken ct)
    {
        await using var command = Database.CreateCommand($"""SELECT "Status", "LeaseToken" FROM {inbox} WHERE "Id" = @id""");
        command.Parameters.AddWithValue("id", message.Id);
        await using var reader = await command.ExecuteReaderAsync(ct);
        if (!await reader.ReadAsync(ct))
        {
            return InboxResult.Unknown;
        }

        var status = reader.GetInt16(0);
        var holder = await reader.GetFieldValueAsync<Guid?>(1, ct);
        return status switch
        {
            MessageStatus.Done => InboxResult.Processed,
            MessageStatus.Processing when holder != token => InboxResult.TakenOver,
            _ => InboxResult.Unknown,
        };
    }
}
