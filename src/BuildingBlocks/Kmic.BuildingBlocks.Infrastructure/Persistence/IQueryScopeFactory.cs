using Kmic.BuildingBlocks.Application.Execution;

namespace Kmic.BuildingBlocks.Infrastructure.Persistence;

/// <summary>在单例服务中使用模块查询上下文的工厂</summary>
/// <remarks>每次调用均创建独立依赖注入作用域，并以系统身份执行查询。</remarks>
public interface IQueryScopeFactory
{
    /// <summary>在新建作用域中获取指定模块的查询上下文并执行查询</summary>
    /// <remarks>禁止将查询上下文或未物化的延迟查询传出回调作用域。</remarks>
    Task<TResult> RunAsync<TContext, TResult>(CallOrigin origin, Func<TContext, CancellationToken, Task<TResult>> work, CancellationToken ct)
        where TContext : ModuleQueryDbContext;
}
