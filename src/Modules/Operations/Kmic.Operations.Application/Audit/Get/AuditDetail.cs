using System.Text.Json;

namespace Kmic.Operations.Application.Audit.Get;

/// <summary>审计记录详情</summary>
/// <param name="ActualUserId">模拟身份时的实际操作人 ID</param>
/// <param name="OnBehalfOfUserId">发起原始请求的用户 ID</param>
public sealed record AuditDetail(
    Guid Id,
    DateTimeOffset OccurredAt,
    DateTimeOffset ReceivedAt,
    string Module,
    string Action,
    string Origin,
    Guid? ActorUserId,
    string? ActorName,
    Guid? ActualUserId,
    string? ActualName,
    Guid? RoleId,
    string? RoleName,
    Guid? SessionId,
    Guid? OnBehalfOfUserId,
    string? ClientIp,
    string TraceId,
    IReadOnlyList<AuditTargetItem> Targets,
    JsonElement Changes,
    JsonElement Details);
