namespace Kmic.BuildingBlocks.Contracts.Snapshots;

/// <summary>快照分页结果</summary>
/// <param name="Next">下一页游标，无数据时为 null</param>
public sealed record SnapshotPage<TSnapshot>(IReadOnlyList<SnapshotItem<TSnapshot>> Items, Guid? Next);
