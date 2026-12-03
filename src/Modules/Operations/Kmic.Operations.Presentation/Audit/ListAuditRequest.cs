using System.ComponentModel;
using Kmic.BuildingBlocks.Domain.Identifiers;

namespace Kmic.Operations.Presentation.Audit;

/// <param name="ActualUserId">模拟操作时的实际操作人 ID</param>
/// <param name="After">翻页游标，首页不传</param>
public sealed record ListAuditRequest(
    DateTimeOffset From,
    DateTimeOffset To,
    UserId? ActorUserId,
    UserId? ActualUserId,
    string? Module,
    string? Action,
    string? ResourceType,
    Guid? ResourceId,
    string? After,
    [property: DefaultValue(50)] int Limit = 50);
