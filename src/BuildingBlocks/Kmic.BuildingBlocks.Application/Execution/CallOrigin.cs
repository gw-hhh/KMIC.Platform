namespace Kmic.BuildingBlocks.Application.Execution;

public enum CallOrigin
{
    Http,

    /// <summary>其他模块通过 Contracts 接口发起的调用</summary>
    ModuleCall,

    /// <summary>收件箱集成消息处理</summary>
    Inbox,

    /// <summary>定时任务触发，以系统身份执行</summary>
    ScheduledJob,

    BackgroundJob,

    Startup,
}
