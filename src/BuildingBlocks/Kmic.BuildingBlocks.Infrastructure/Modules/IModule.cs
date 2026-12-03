using System.Reflection;
using Kmic.BuildingBlocks.Application.Integration;
using Kmic.BuildingBlocks.Application.Scheduling;
using Microsoft.Extensions.DependencyInjection;

namespace Kmic.BuildingBlocks.Infrastructure.Modules;

/// <summary>模块服务端注册接口</summary>
public interface IModule
{
    /// <summary>模块名称（须与 ModuleInfo.Name 一致）</summary>
    string Name { get; }

    /// <summary>模块 Application 程序集（用于扫描用例与声明）</summary>
    Assembly ApplicationAssembly { get; }

    /// <summary>注册 DbContext、仓储与 Contracts 等手动服务</summary>
    void AddServices(IServiceCollection services);

    /// <summary>声明依赖的模块</summary>
    void DeclareDependencies(IModuleDependencies dependencies)
    {
    }

    /// <summary>声明订阅的集成事件</summary>
    void ConfigureMessaging(IMessagingBuilder messaging)
    {
    }

    /// <summary>注册仅在 Worker 运行的后台组件</summary>
    void AddWorkerServices(IServiceCollection services)
    {
    }

    /// <summary>声明定时任务</summary>
    void ConfigureScheduling(ISchedulingBuilder scheduling)
    {
    }
}
