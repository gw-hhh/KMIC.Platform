using System.Data.Common;
using Kmic.BuildingBlocks.Application.Execution;

namespace Kmic.BuildingBlocks.Infrastructure.Persistence;

internal sealed class IndependentDatabase(DataSources dataSources, ExecutionScope execution) : IIndependentDatabase
{
    public async Task<TResult> InTransactionAsync<TResult>(Func<DbConnection, DbTransaction, CancellationToken, Task<TResult>> work, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(work);

        // 借用读池开启独立短事务，避免在命令事务占满事务池时再申请新连接引发连接池自锁
        await using var connection = await dataSources.Reads(execution.EntryOrigin).OpenConnectionAsync(ct);
        await using var transaction = await connection.BeginTransactionAsync(ct);
        var result = await work(connection, transaction, ct);
        await transaction.CommitAsync(ct);
        return result;
    }
}
