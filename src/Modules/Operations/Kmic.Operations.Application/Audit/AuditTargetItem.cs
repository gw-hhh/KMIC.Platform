namespace Kmic.Operations.Application.Audit;

/// <summary>审计记录中的操作对象</summary>
public sealed record AuditTargetItem(string ResourceType, Guid ResourceId);
