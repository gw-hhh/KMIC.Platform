using Kmic.BuildingBlocks.Application.Access;

namespace Kmic.BuildingBlocks.Application.Execution;

public interface IExecutionContext
{
    CallOrigin Origin { get; }

    ICurrentUser User { get; }

    /// <summary>当前请求的访问上下文</summary>
    /// <remarks>以系统身份执行或处于匿名请求时为 null。</remarks>
    IAccessContext? Access { get; }

    bool InCommand { get; }
}
