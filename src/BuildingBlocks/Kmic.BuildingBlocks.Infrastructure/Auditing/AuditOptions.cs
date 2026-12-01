namespace Kmic.BuildingBlocks.Infrastructure.Auditing;

/// <summary>审计配置</summary>
public sealed class AuditOptions
{
    public const string Section = "Kmic:Audit";

    /// <summary>审计字段最大长度，超长截断并附带摘要</summary>
    public int MaxValueLength { get; set; } = 1000;
}
