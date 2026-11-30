using System.Reflection;
using Kmic.BuildingBlocks.Application.Authorization;
using Kmic.BuildingBlocks.Application.Execution;
using Kmic.BuildingBlocks.Application.Security;
using Microsoft.EntityFrameworkCore;

namespace Kmic.BuildingBlocks.Infrastructure.Persistence;

/// <summary>在 DI 容器之外独立创建模块上下文的工具，默认使用系统身份</summary>
public static class StandaloneContexts
{
    /// <summary>按指定连接串创建模块写入上下文</summary>
    /// <remarks>仅供迁移工具与测试初始化使用，需持久化时请调用 SaveForToolAsync，业务代码中严禁使用。</remarks>
    public static TContext Create<TContext>(string connectionString)
        where TContext : ModuleDbContext
    {
        var options = new DbContextOptionsBuilder<TContext>().UseNpgsql(connectionString).Options;
        return (TContext)Activator.CreateInstance(typeof(TContext), options, Services(typeof(TContext)))!;
    }

    // 模型校验需核对数据范围对象定义，从上下文所在程序集及其引用的 Kmic.* 程序集中扫描读取
    private static ModuleDbContextServices Services(Type contextType)
    {
        var execution = new ExecutionScope();
        execution.Initialize(CallOrigin.Startup, CurrentUser.System());
        var assemblies = contextType.Assembly.GetReferencedAssemblies()
            .Where(name => name.Name?.StartsWith("Kmic.", StringComparison.Ordinal) == true)
            .Select(Assembly.Load)
            .Prepend(contextType.Assembly);
        return new ModuleDbContextServices(
            execution,
            new UnrestrictedDataScope(),
            DataScopeObjectCatalog.FromAssemblies(assemblies),
            TimeProvider.System,
            new SaveChangesGate(),
            new NoSecurityEvents());
    }

    private sealed class UnrestrictedDataScope : IDataScope
    {
        public bool Unrestricted => true;

        public EffectiveScope For(string scopeObject) => EffectiveScope.Unrestricted;
    }

    private sealed class NoSecurityEvents : ISecurityEventWriter
    {
        public void Write(SecurityEvent securityEvent) =>
            throw new InvalidOperationException("迁移与设计时工具不写安全事件。");
    }
}
