namespace Kmic.Operations.Application.Audit.List;

/// <summary>审计记录列表项</summary>
/// <param name="ActualUserId">模拟身份时的实际操作人 ID</param>
public sealed record AuditListItem(
    Guid Id,
    DateTimeOffset OccurredAt,
    string Module,
    string Action,
    string Origin,
    Guid? ActorUserId,
    string? ActorName,
    Guid? ActualUserId,
    string? ActualName,
    string TraceId,
    IReadOnlyList<AuditTargetItem> Targets);
