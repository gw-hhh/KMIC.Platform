using Kmic.BuildingBlocks.Application.Features;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.FeatureManagement;

namespace Kmic.BuildingBlocks.Infrastructure.Features;

/// <summary>功能开关 DI 注册</summary>
public static class FeatureServiceCollectionExtensions
{
    /// <summary>功能开关配置节（读取 Kmic:Features 下布尔值或过滤器）</summary>
    public const string Section = "Kmic:Features";

    /// <summary>注册基于部署配置的功能开关服务，配置变更后须重启生效</summary>
    public static IServiceCollection AddKmicFeatures(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        services.AddFeatureManagement(configuration.GetSection(Section));
        services.TryAddScoped<IFeatureFlags, FeatureFlags>();
        return services;
    }
}
