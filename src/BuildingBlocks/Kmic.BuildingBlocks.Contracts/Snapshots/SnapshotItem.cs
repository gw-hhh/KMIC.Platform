namespace Kmic.BuildingBlocks.Contracts.Snapshots;

/// <summary>快照及其来源版本号</summary>
public sealed record SnapshotItem<TSnapshot>(TSnapshot Snapshot, long SourceVersion);
