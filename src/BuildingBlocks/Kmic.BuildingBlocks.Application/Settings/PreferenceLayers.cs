namespace Kmic.BuildingBlocks.Application.Settings;

/// <summary>偏好配置层级</summary>
/// <remarks>读取优先级从高到低为 UserRole、Role、System、默认值。</remarks>
[Flags]
public enum PreferenceLayers
{
    /// <summary>无，声明时禁止使用</summary>
    None = 0,

    System = 1,

    Role = 2,

    /// <summary>用户在角色下的个人设置</summary>
    UserRole = 4,

    All = System | Role | UserRole,
}
