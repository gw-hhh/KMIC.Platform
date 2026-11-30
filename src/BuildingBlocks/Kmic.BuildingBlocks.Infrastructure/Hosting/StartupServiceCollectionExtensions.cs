using Kmic.BuildingBlocks.Application.Startup;
using Kmic.BuildingBlocks.Infrastructure.Messaging;
using Kmic.BuildingBlocks.Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Kmic.BuildingBlocks.Infrastructure.Hosting;

/// <summary>启动任务 DI 注册</summary>
public static class StartupServiceCollectionExtensions
{
    /// <summary>注册启动任务运行器及迁移检查、消息路由注册、读模型重建等框架内置启动任务</summary>
    /// <remarks>Api 与 Worker 实例均须注册，且须早于依赖 StartupState 等待就绪的后台组件</remarks>
    public static IServiceCollection AddKmicStartupTasks(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.TryAddSingleton<StartupState>();
        services.AddHostedService<StartupTaskRunner>();
        services.AddScoped<IStartupTask, MigrationCheckTask>();
        services.AddScoped<IStartupTask, RegisterMessageRoutesTask>();
        services.AddScoped<IStartupTask, QueueReadModelRebuildsTask>();
        return services;
    }
}
