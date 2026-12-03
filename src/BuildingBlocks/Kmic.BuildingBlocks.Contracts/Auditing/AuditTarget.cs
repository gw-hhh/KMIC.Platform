namespace Kmic.BuildingBlocks.Contracts.Auditing;

/// <summary>操作对象</summary>
public sealed record AuditTarget(string ResourceType, Guid ResourceId);
