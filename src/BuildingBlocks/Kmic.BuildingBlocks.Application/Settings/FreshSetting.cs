namespace Kmic.BuildingBlocks.Application.Settings;

/// <summary>系统设置及保存时间，未保存时取默认值且 <paramref name="SavedAt"/> 为 <see langword="null"/></summary>
public sealed record FreshSetting<T>(T Value, DateTimeOffset? SavedAt)
    where T : class, ISystemSetting<T>;
