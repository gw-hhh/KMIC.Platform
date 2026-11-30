using System.Data.Common;

namespace Kmic.BuildingBlocks.Infrastructure.Persistence;

/// <summary>在当前命令事务之外开启独立事务的访问入口</summary>
/// <remarks>独立事务看不到当前事务尚未提交的数据，且严禁修改当前命令已锁定的行以免发生死锁。</remarks>
public interface IIndependentDatabase
{
    /// <summary>开启新连接与独立事务执行操作，正常完成提交，异常时自动回滚</summary>
    Task<TResult> InTransactionAsync<TResult>(Func<DbConnection, DbTransaction, CancellationToken, Task<TResult>> work, CancellationToken ct);
}
