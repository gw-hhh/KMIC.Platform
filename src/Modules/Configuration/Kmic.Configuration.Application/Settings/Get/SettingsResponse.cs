namespace Kmic.Configuration.Application.Settings.Get;

/// <summary>全部系统设置</summary>
/// <param name="Obsolete">代码已移除但库中仍有残留的设置</param>
public sealed record SettingsResponse(IReadOnlyList<SettingItem> Settings, IReadOnlyList<ObsoleteSettingItem> Obsolete);
