using Kmic.BuildingBlocks.Application.ReadModels;
using Kmic.BuildingBlocks.Contracts.Snapshots;

namespace Kmic.BuildingBlocks.Application.Integration;

public sealed class SubscriptionOptions
{
    public bool IsOrdered { get; private set; }

    internal IReadModelRebuild? Rebuild { get; private set; }

    /// <summary>启用顺序消费，同键消息顺序处理，前驱死信会阻塞后续消息</summary>
    public SubscriptionOptions Ordered()
    {
        IsOrdered = true;
        return this;
    }

    /// <summary>配置快照重建读模型策略，映射逻辑须与增量同步一致</summary>
    public SubscriptionOptions RebuildWith<TSource, TSnapshot, TRow>(Func<SnapshotItem<TSnapshot>, TRow> toRow)
        where TSource : class, ISnapshotSource<TSnapshot>
        where TRow : class, IReadModel
    {
        ArgumentNullException.ThrowIfNull(toRow);
        Rebuild = new ReadModelRebuild<TSource, TSnapshot, TRow>(toRow);
        return this;
    }
}
