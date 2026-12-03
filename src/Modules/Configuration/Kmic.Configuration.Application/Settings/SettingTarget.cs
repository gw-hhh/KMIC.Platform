namespace Kmic.Configuration.Application.Settings;

/// <summary>设置策略目标；由处理器提供，策略不访问目录</summary>
public sealed record SettingTarget(string Key, string EditPermission);
