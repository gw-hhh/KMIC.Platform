namespace Kmic.BuildingBlocks.Infrastructure.Hosting;

/// <summary>实例运行角色，由配置项 Kmic:Roles 解析</summary>
[Flags]
public enum HostRoles
{
    /// <summary>未指定角色，启动校验会拒绝</summary>
    None = 0,

    /// <summary>处理 HTTP 请求</summary>
    Api = 1,

    /// <summary>消息投递与消费、后台作业与定时调度</summary>
    Worker = 2,
}
