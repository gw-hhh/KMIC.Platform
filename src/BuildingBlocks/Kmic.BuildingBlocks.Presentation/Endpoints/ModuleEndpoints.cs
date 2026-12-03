namespace Kmic.BuildingBlocks.Presentation.Endpoints;

/// <summary>模块端点注册基类，路由前缀固定为 /api/v1/{模块名小写连字符}</summary>
public abstract class ModuleEndpoints
{
    /// <summary>模块名称，须与 Infrastructure 层模块注册名称一致</summary>
    public abstract string Module { get; }

    /// <summary>模块级路由组扩展配置</summary>
    public virtual void ConfigureGroup(RouteGroupBuilder group)
    {
    }

    /// <summary>发现模块端点类型，默认扫描当前程序集全部 IEndpoint</summary>
    protected virtual IEnumerable<Type> FindEndpointTypes() =>
        GetType().Assembly.GetTypes().Where(t => t is { IsClass: true, IsAbstract: false } && typeof(IEndpoint).IsAssignableFrom(t));

    // 按类型全名排序保证注册顺序稳定
    internal IEnumerable<IEndpoint> CreateEndpoints() => FindEndpointTypes()
        .OrderBy(t => t.FullName, StringComparer.Ordinal)
        .Select(t => (IEndpoint)(Activator.CreateInstance(t, nonPublic: true) ?? throw new InvalidOperationException($"无法创建端点 {t.FullName}。")));
}
