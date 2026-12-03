namespace Kmic.BuildingBlocks.Infrastructure.Observability;

/// <summary>数据库观测配置</summary>
public sealed class DatabaseDiagnosticsOptions
{
    public const string Section = "Kmic:Observability";

    /// <summary>慢查询告警阈值，单位为毫秒</summary>
    public int SlowQueryMs { get; set; } = 500;

    /// <summary>是否记录参数化 SQL（关闭则仅记语句类型，以符合脱敏要求）</summary>
    public bool RecordSqlText { get; set; } = true;

    /// <summary>积压量表采样间隔</summary>
    /// <remarks>超过 3 个采样间隔未更新则停止上报</remarks>
    public TimeSpan BacklogSampleInterval { get; set; } = TimeSpan.FromSeconds(30);
}
