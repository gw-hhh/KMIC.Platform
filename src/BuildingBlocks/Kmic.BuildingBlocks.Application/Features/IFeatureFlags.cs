namespace Kmic.BuildingBlocks.Application.Features;

/// <summary>功能开关读取接口</summary>
/// <remarks>开关配置源自部署配置，修改后须重启应用才能生效。</remarks>
public interface IFeatureFlags
{
    /// <summary>判断指定功能开关是否启用</summary>
    /// <remarks>未在配置中声明的开关默认视为关闭。</remarks>
    ValueTask<bool> IsEnabledAsync(string name, CancellationToken ct);

    /// <summary>获取当前启用的功能开关名称列表，按名称字典序排列</summary>
    ValueTask<IReadOnlyList<string>> EnabledAsync(CancellationToken ct);
}
