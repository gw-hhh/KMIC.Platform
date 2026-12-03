namespace Kmic.Configuration.Application.Settings;

/// <summary>设置字段定义，供管理页生成编辑控件</summary>
/// <param name="Name">camelCase 字段名</param>
/// <param name="Type">bool、int、long、decimal、double、string、guid、date、time、dateTime、timeSpan</param>
public sealed record SettingFieldInfo(string Name, string Type, string DisplayName, string? Unit, bool IsNullable, bool IsArray);
