using Kmic.BuildingBlocks.Application.Security;

namespace Kmic.Identity.Application.SecurityEvents;

/// <summary>安全事件列表项</summary>
/// <param name="ActualUserId">模拟身份时的实际操作人 ID</param>
public sealed record SecurityEventItem(
    Guid Id,
    DateTimeOffset OccurredAt,
    string Type,
    SecuritySeverity Severity,
    string? Reason,
    Guid? UserId,
    Guid? ActualUserId,
    Guid? RoleId,
    Guid? SessionId,
    string? AttemptedAccount,
    string? ClientIp,
    string? ResourceType,
    Guid? ResourceId,
    IReadOnlyDictionary<string, string>? Details,
    string TraceId);
