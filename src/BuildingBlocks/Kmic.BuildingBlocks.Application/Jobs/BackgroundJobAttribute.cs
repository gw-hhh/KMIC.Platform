namespace Kmic.BuildingBlocks.Application.Jobs;

/// <summary>声明后台作业元数据，须二选一配置 Permission 或 SystemOnly = true</summary>
[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
public sealed class BackgroundJobAttribute(string name, string displayName) : Attribute
{
    public string Name { get; } = name;

    public string DisplayName { get; } = displayName;

    /// <summary>作业参数契约版本号，从 1 开始递增</summary>
    public int Version { get; init; } = 1;

    /// <summary>提交与执行时校验的权限点编码</summary>
    public string Permission { get; init; } = "";

    public bool SystemOnly { get; init; }

    /// <summary>中断后是否允许续跑，仅在已维护检查点或重放无副作用时启用</summary>
    public bool Resumable { get; init; }

    /// <summary>单用户并发上限，统计范围包含排队中与运行中的作业</summary>
    public int MaxConcurrentPerUser { get; init; } = 3;

    /// <summary>作业结束时是否记录审计，Export 导出作业必须启用</summary>
    public bool Audited { get; init; }
}
