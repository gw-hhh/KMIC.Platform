namespace Kmic.BuildingBlocks.Application.ReadModels;

/// <summary>读模型写入器，在增量同步命令处理器中调用</summary>
public interface IReadModelWriter<in T>
    where T : class, IReadModel
{
    /// <summary>实时同步写入，返回本次是否实际更新</summary>
    /// <remarks>仅当本地记录处于非终态且来源版本号更低时执行覆盖，避免乱序或过时消息回退数据。</remarks>
    Task<bool> UpsertAsync(T row, CancellationToken ct);

    /// <summary>处理源端物理删除快照，将本地记录置为终态</summary>
    /// <remarks>调用时 <paramref name="row"/> 仅需填充 ID、来源版本与状态，其余展示字段填占位值即可。</remarks>
    Task<bool> PurgeAsync(T row, CancellationToken ct);

    /// <summary>重建扫描写入</summary>
    /// <remarks>版本不低于本地时覆盖更新并记录当前轮次 ID；已处终态的记录直接跳过。</remarks>
    Task<bool> UpsertFromScanAsync(T row, Guid runId, CancellationToken ct);
}
