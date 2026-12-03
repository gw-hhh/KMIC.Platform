namespace Kmic.BuildingBlocks.Application.Features;

/// <summary>功能开关读取接口，配置源自部署项且修改后须重启生效</summary>
public interface IFeatureFlags
{
    /// <summary>判断功能开关是否启用，未声明的开关默认关闭</summary>
    ValueTask<bool> IsEnabledAsync(string name, CancellationToken ct);

    /// <summary>获取当前启用的功能开关名称列表，按名称字典序排列</summary>
    ValueTask<IReadOnlyList<string>> EnabledAsync(CancellationToken ct);
}
