using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Kmic.BuildingBlocks.Application.Execution;
using Kmic.BuildingBlocks.Application.Observability;
using Kmic.BuildingBlocks.Application.Security;
using Kmic.BuildingBlocks.Application.Serialization;
using Microsoft.Extensions.Logging;

namespace Kmic.BuildingBlocks.Infrastructure.SecurityEvents;

internal sealed class SecurityEventWriter(
    IExecutionContext execution, TimeProvider time, SecurityEventQueue queue, FrameworkMetrics metrics, ILogger<SecurityEventWriter> logger) : ISecurityEventWriter
{
    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "记录安全事件失败时仅记录日志，不能阻断主请求流程")]
    public void Write(SecurityEvent securityEvent)
    {
        ArgumentNullException.ThrowIfNull(securityEvent);

        try
        {
            // 指标计数与入队均在非阻塞内存通道上执行，确保安全审计异常不影响业务主流程
            var record = Build(securityEvent);
            metrics.SecurityEvent(record.Type, securityEvent.Severity.ToString());
            if (!queue.TryWrite(record))
            {
                metrics.SecurityEventDropped();
                SecurityEventLog.Dropped(logger, record.Type, record.Severity, record.Reason);
            }
        }
        catch (Exception exception)
        {
            SecurityEventLog.RecordFailed(logger, exception, securityEvent.Type);
        }
    }

    private static string? Cut(string? value, int length) => value is { } text && text.Length > length ? text[..length] : value;

    private SecurityEventRecord Build(SecurityEvent securityEvent)
    {
        var user = execution.User;
        return new SecurityEventRecord
        {
            Id = Guid.CreateVersion7(),
            OccurredAt = time.GetUtcNow(),
            Type = Cut(securityEvent.Type, 100)!,
            Severity = (short)securityEvent.Severity,
            Reason = Cut(securityEvent.Reason, 200),
            // 登录失败等未认证场景允许事件自带目标用户 ID；若为管理员代理操作，则额外保留实际操作人
            UserId = securityEvent.UserId ?? user.UserId?.Value,
            ActualUserId = user.ActualUserId?.Value,
            RoleId = user.RoleId?.Value,
            SessionId = user.SessionId?.Value,
            AttemptedAccount = Cut(securityEvent.AttemptedAccount, 100),
            ResourceType = Cut(securityEvent.ResourceType, 200),
            ResourceId = securityEvent.ResourceId,
            Details = securityEvent.Details is { Count: > 0 } details ? JsonSerializer.Serialize(details, KmicJsonOptions.Stored) : null,
            TraceId = Activity.Current?.TraceId.ToString() ?? new string('0', 32),
        };
    }
}
