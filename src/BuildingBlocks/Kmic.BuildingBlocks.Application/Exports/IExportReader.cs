using Kmic.BuildingBlocks.Domain.Results;

namespace Kmic.BuildingBlocks.Application.Exports;

/// <summary>导出作业流式数据读取器，仅限在后台作业中调用</summary>
public interface IExportReader<TQueryDb>
    where TQueryDb : class
{
    /// <summary>流式读取查询结果并逐行写入导出目标</summary>
    /// <remarks>成功时返回写入总行数；若结果集超出导出上限则返回 Common.ExportTooLarge，调用方须丢弃已写入的临时内容。</remarks>
    Task<Result<long>> ReadAsync<T>(Func<TQueryDb, IQueryable<T>> query, Func<T, CancellationToken, ValueTask> write, CancellationToken ct);
}
