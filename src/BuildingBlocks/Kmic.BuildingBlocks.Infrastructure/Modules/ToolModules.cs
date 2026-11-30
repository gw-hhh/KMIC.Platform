namespace Kmic.BuildingBlocks.Infrastructure.Modules;

/// <summary>供迁移程序与运维命令使用的模块集合</summary>
public sealed class ToolModules
{
    private readonly List<(IModule Module, bool NonProductionOnly)> _modules = [];

    /// <summary>注册模块</summary>
    public ToolModules Add<TModule>(bool nonProductionOnly = false)
        where TModule : IModule, new()
    {
        _modules.Add((new TModule(), nonProductionOnly));
        return this;
    }

    /// <summary>按名称排序获取当前环境需处理的模块列表，仅按非生产标记过滤，不排除已禁用模块</summary>
    public IReadOnlyList<IModule> For(bool production) =>
    [
        .. _modules
            .Where(m => !production || !m.NonProductionOnly)
            .Select(m => m.Module)
            .OrderBy(m => m.Name, StringComparer.Ordinal),
    ];
}
