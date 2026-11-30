namespace Kmic.BuildingBlocks.Infrastructure.Observability;

/// <summary>数据库观测配置，用于控制慢查询阈值与积压采样周期</summary>
public sealed class DatabaseDiagnosticsOptions
{
    public const string Section = "Kmic:Observability";

    /// <summary>慢查询告警阈值，单位为毫秒</summary>
    public int SlowQueryMs { get; set; } = 500;

    /// <summary>是否在慢查询日志中输出参数化 SQL</summary>
    /// <remarks>开启后会记录含表名和列名的语句模板，生产环境若需严格脱敏可关闭以仅输出语句类型。</remarks>
    public bool RecordSqlText { get; set; } = true;

    /// <summary>积压量表采样间隔</summary>
    /// <remarks>超过三个采样间隔未成功更新时视为数据过期，量表将自动停止上报。</remarks>
    public TimeSpan BacklogSampleInterval { get; set; } = TimeSpan.FromSeconds(30);
}
