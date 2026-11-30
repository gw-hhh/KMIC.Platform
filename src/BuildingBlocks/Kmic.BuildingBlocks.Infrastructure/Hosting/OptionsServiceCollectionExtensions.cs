using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Kmic.BuildingBlocks.Infrastructure.Hosting;

/// <summary>部署配置 DI 注册</summary>
public static class OptionsServiceCollectionExtensions
{
    /// <summary>注册部署配置类并绑定配置节，在启动时执行数据注解校验</summary>
    /// <remarks>需在运行时动态调整的参数请改用系统设置</remarks>
    public static OptionsBuilder<TOptions> AddKmicOptions<TOptions>(this IServiceCollection services, string section)
        where TOptions : class
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentException.ThrowIfNullOrWhiteSpace(section);

        return services.AddOptions<TOptions>()
            .BindConfiguration(section)
            .ValidateDataAnnotations()
            .ValidateOnStart();
    }
}
