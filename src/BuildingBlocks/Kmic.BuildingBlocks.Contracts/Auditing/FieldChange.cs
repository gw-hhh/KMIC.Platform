namespace Kmic.BuildingBlocks.Contracts.Auditing;

/// <summary>字段变更</summary>
public sealed record FieldChange(string Field, string? Old, string? New, bool Masked);
