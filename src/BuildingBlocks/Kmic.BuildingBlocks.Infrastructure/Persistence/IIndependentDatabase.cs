using System.Data.Common;

namespace Kmic.BuildingBlocks.Infrastructure.Persistence;

/// <summary>在当前命令事务之外开启独立事务的访问入口</summary>
/// <remarks>不可见当前未提交数据，严禁修改当前命令已锁定行防死锁</remarks>
public interface IIndependentDatabase
{
    /// <summary>开启新连接与独立事务执行操作，正常完成提交，异常时自动回滚</summary>
    Task<TResult> InTransactionAsync<TResult>(Func<DbConnection, DbTransaction, CancellationToken, Task<TResult>> work, CancellationToken ct);
}
