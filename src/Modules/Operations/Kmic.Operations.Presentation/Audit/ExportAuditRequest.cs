using Kmic.BuildingBlocks.Domain.Identifiers;

namespace Kmic.Operations.Presentation.Audit;

/// <param name="ActualUserId">模拟操作时的实际操作人 ID</param>
public sealed record ExportAuditRequest(
    DateTimeOffset From,
    DateTimeOffset To,
    UserId? ActorUserId = null,
    UserId? ActualUserId = null,
    string? Module = null,
    string? Action = null,
    string? ResourceType = null,
    Guid? ResourceId = null);
