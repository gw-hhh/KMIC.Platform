namespace Kmic.BuildingBlocks.Contracts.Auditing;

/// <summary>实体变更</summary>
public sealed record EntityChange(string Entity, Guid EntityId, ChangeKind Kind, IReadOnlyList<FieldChange> Fields);
