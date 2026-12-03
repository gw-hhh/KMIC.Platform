namespace Kmic.BuildingBlocks.Testing.Metrics;

/// <summary>单次指标度量记录</summary>
public sealed record RecordedMeasurement(string Instrument, double Value, IReadOnlyDictionary<string, string> Tags);
