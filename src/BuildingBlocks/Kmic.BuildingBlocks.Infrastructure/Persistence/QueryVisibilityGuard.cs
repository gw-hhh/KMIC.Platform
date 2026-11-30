using System.Data.Common;
using Kmic.BuildingBlocks.Application;
using Kmic.BuildingBlocks.Application.Execution;
using Kmic.BuildingBlocks.Infrastructure.Pipeline;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Kmic.BuildingBlocks.Infrastructure.Persistence;

internal sealed class QueryVisibilityGuard(ExecutionScope execution, ModuleWriteContexts writeContexts) : DbCommandInterceptor
{
    public override InterceptionResult<DbDataReader> ReaderExecuting(DbCommand command, CommandEventData eventData, InterceptionResult<DbDataReader> result)
    {
        Check(eventData);
        return result;
    }

    public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(
        DbCommand command,
        CommandEventData eventData,
        InterceptionResult<DbDataReader> result,
        CancellationToken cancellationToken = default)
    {
        Check(eventData);
        return ValueTask.FromResult(result);
    }

    public override InterceptionResult<object> ScalarExecuting(DbCommand command, CommandEventData eventData, InterceptionResult<object> result)
    {
        Check(eventData);
        return result;
    }

    public override ValueTask<InterceptionResult<object>> ScalarExecutingAsync(
        DbCommand command,
        CommandEventData eventData,
        InterceptionResult<object> result,
        CancellationToken cancellationToken = default)
    {
        Check(eventData);
        return ValueTask.FromResult(result);
    }

    private void Check(CommandEventData eventData)
    {
        // 只读查询上下文使用独立读连接，无法看到当前命令写入上下文里尚未保存或尚未提交的变更；
        // 开发与测试环境开启检测后，一旦在产生未保存修改后发起只读查询即直接报错暴露问题
        if (!execution.InCommand || eventData.Context is not ModuleQueryDbContext query)
        {
            return;
        }

        var module = ModuleNames.Of(query.GetType());
        if (writeContexts.Get(module).ChangeTracker.HasChanges())
        {
            throw new InvalidOperationException(
                "这次查询读不到命令里还没保存的修改。要用刚改的数据就从仓储取，或者把查询放到修改之前。");
        }
    }
}
