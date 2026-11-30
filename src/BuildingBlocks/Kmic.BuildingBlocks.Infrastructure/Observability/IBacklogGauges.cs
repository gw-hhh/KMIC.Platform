namespace Kmic.BuildingBlocks.Infrastructure.Observability;

/// <summary>模块自定义积压量表接口</summary>
/// <remarks>实现方查询时应使用后台连接池，且仅统计未完成记录以避免全表扫描。</remarks>
public interface IBacklogGauges
{
    /// <summary>所属 Meter 名称，例如 Kmic.Notifications</summary>
    string MeterName { get; }

    IReadOnlyList<BacklogGauge> Gauges { get; }

    Task<IReadOnlyList<BacklogReading>> ReadAsync(CancellationToken ct);
}
