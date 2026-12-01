namespace Kmic.BuildingBlocks.Application.ReadModels;

/// <summary>读模型写入器，在增量同步命令处理器中调用</summary>
public interface IReadModelWriter<in T>
    where T : class, IReadModel
{
    /// <summary>实时同步写入（非终态且来源版本更高时覆盖），返回是否更新</summary>
    Task<bool> UpsertAsync(T row, CancellationToken ct);

    /// <summary>处理物理删除快照置终态，<paramref name="row"/> 只需填 ID、版本与状态</summary>
    Task<bool> PurgeAsync(T row, CancellationToken ct);

    /// <summary>重建扫描写入，版本不低于本地时更新并记轮次 ID，终态跳过</summary>
    Task<bool> UpsertFromScanAsync(T row, Guid runId, CancellationToken ct);
}
