namespace Kmic.BuildingBlocks.Contracts.Snapshots;

/// <summary>全量快照数据源，含已停用及已删除数据</summary>
/// <remarks>仅限系统身份调用</remarks>
public interface ISnapshotSource<TSnapshot>
{
    /// <summary>按 ID 分页读取</summary>
    /// <param name="after">上一页末条记录的 ID，首页传 null</param>
    Task<SnapshotPage<TSnapshot>> GetPageAsync(Guid? after, int size, CancellationToken ct);

    /// <summary>按 ID 批量读取快照，不含已物理删除的记录</summary>
    Task<IReadOnlyDictionary<Guid, SnapshotItem<TSnapshot>>> GetByIdsAsync(IReadOnlyCollection<Guid> ids, CancellationToken ct);
}
