namespace Kmic.BuildingBlocks.Application.Authorization;

/// <summary>声明权限点元数据</summary>
[AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = false)]
public sealed class PermissionAttribute(string displayName) : Attribute
{
    public string DisplayName { get; } = displayName;

    /// <summary>是否属于物理删除、模拟登录、全量导出等高风险敏感操作</summary>
    public bool Sensitive { get; init; }

    /// <summary>权限点更名前的旧编码，供启动同步迁移授权，各环境同步完成后可移除</summary>
    public string? RenamedFrom { get; init; }
}
