namespace Kmic.BuildingBlocks.Application.Jobs;

public enum JobCancellationReason
{
    /// <summary>用户手动取消</summary>
    UserRequested,

    /// <summary>宿主实例停机</summary>
    Shutdown,

    /// <summary>超出最长运行时限</summary>
    Timeout,

    /// <summary>提交人账号被禁用</summary>
    SubmitterDisabled,
}
