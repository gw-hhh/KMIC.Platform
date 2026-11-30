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
    /// <summary>注册消息投递与消费后台循环，仅在 Worker 角色实例调用</summary>
    /// <remarks>调用前须先注册启动任务，以便等待路由登记完成后再开始消费</remarks>
    public static IServiceCollection AddKmicMessagingWorker(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        AddListener(services);
        services.AddHostedService<MessagingWorker>();
        return services;
    }

    /// <summary>注册后台作业消费循环与读模型重建作业处理器，仅在 Worker 角色实例调用</summary>
    /// <remarks>调用前须先注册启动任务，以便等待就绪信号后再领取作业</remarks>
    public static IServiceCollection AddKmicJobWorker(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        AddListener(services);
        services.TryAddScoped<IJobHandler<ReadModelRebuildJob>, ReadModelRebuildHandler>();
        services.AddHostedService<JobWorker>();
        return services;
    }

    /// <summary>注册消息容量保护采样器与本地状态缓存</summary>
    /// <remarks>总容量由可选的 IMessagingCapacitySource 提供，未注册时保持原状不触发熔断</remarks>
    public static IServiceCollection AddKmicMessagingAdmission(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.TryAddSingleton<StartupState>();
        services.TryAddSingleton<MessagingAdmission>();
        services.TryAddSingleton<AdmissionSampler>();
        services.AddHostedService(provider => provider.GetRequiredService<AdmissionSampler>());
        return services;
    }

    // 投递、处理与作业执行复用同一数据库监听连接，按幂等注册确保全局唯一
    internal static void AddListener(IServiceCollection services)
    {
        services.TryAddSingleton<StartupState>();
        services.TryAddSingleton<MessagingSignals>();
        services.TryAddSingleton<MessagingListener>();
        services.TryAddEnumerable(ServiceDescriptor.Singleton<IHostedService, MessagingListenerService>());
    }
}
