using Kmic.BuildingBlocks.Application.Jobs;
using Kmic.BuildingBlocks.Infrastructure.Hosting;
using Kmic.BuildingBlocks.Infrastructure.Jobs;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;

namespace Kmic.BuildingBlocks.Infrastructure.Messaging;

/// <summary>消息与后台作业依赖注入扩展</summary>
public static class MessagingServiceCollectionExtensions
{
    /// <summary>注册消息投递与消费循环（仅 Worker 调用，须晚于启动任务注册）</summary>
    public static IServiceCollection AddKmicMessagingWorker(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        AddListener(services);
        services.AddHostedService<MessagingWorker>();
        return services;
    }

    /// <summary>注册作业消费与读模型重建（仅 Worker，须先注册启动任务）</summary>
    public static IServiceCollection AddKmicJobWorker(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        AddListener(services);
        services.TryAddScoped<IJobHandler<ReadModelRebuildJob>, ReadModelRebuildHandler>();
        services.AddHostedService<JobWorker>();
        return services;
    }

    /// <summary>注册消息容量保护采样与缓存（未配容量源则不熔断）</summary>
    public static IServiceCollection AddKmicMessagingAdmission(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.TryAddSingleton<StartupState>();
        services.TryAddSingleton<MessagingAdmission>();
        services.TryAddSingleton<AdmissionSampler>();
        services.AddHostedService(provider => provider.GetRequiredService<AdmissionSampler>());
        return services;
    }

    // 复用同一监听连接（幂等注册）
    internal static void AddListener(IServiceCollection services)
    {
        services.TryAddSingleton<StartupState>();
        services.TryAddSingleton<MessagingSignals>();
        services.TryAddSingleton<MessagingListener>();
        services.TryAddEnumerable(ServiceDescriptor.Singleton<IHostedService, MessagingListenerService>());
    }
}
