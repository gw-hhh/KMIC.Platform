using Kmic.BuildingBlocks.Application.Execution;

namespace Kmic.BuildingBlocks.Infrastructure.Persistence;

/// <summary>以系统身份在独立 DI 作用域执行模块查询的工厂</summary>
public interface IQueryScopeFactory
{
    /// <summary>在新建作用域执行查询</summary>
    /// <remarks>禁止将上下文或未物化的延迟查询传出回调</remarks>
    Task<TResult> RunAsync<TContext, TResult>(CallOrigin origin, Func<TContext, CancellationToken, Task<TResult>> work, CancellationToken ct)
        where TContext : ModuleQueryDbContext;
}
