using System.Data.Common;
using Microsoft.EntityFrameworkCore.Storage;

namespace Kmic.BuildingBlocks.Infrastructure.Pipeline;

internal static class CommandCommit
{
    // 不可传入请求取消令牌：COMMIT 发出后若在中途取消等待，会无法判断数据库是否已完成持久化；
    // 仅当连接中断或底层明确抛出提交异常时，转为结果未知异常交由上层决策
    public static async Task CommitAsync(IDbContextTransaction transaction)
    {
        ArgumentNullException.ThrowIfNull(transaction);

        try
        {
            await transaction.CommitAsync(CancellationToken.None);
        }
        catch (Exception exception) when (exception is DbException or InvalidOperationException or IOException)
        {
            throw new CommitOutcomeUnknownException("提交没有得到确认，结果未知。", exception);
        }
    }
}
