using Kmic.BuildingBlocks.Domain.Identifiers;

namespace Kmic.BuildingBlocks.Application.Execution;

public interface ICurrentUser
{
    /// <summary>当前操作用户 ID</summary>
    /// <remarks>以系统身份执行或处于匿名请求时为 null。</remarks>
    UserId? UserId { get; }

    RoleId? RoleId { get; }

    bool IsSystem { get; }

    bool IsImpersonating { get; }

    UserId? ActualUserId { get; }

    SessionId? SessionId { get; }

    /// <summary>最初触发当前流程的原始操作人</summary>
    /// <remarks>以系统身份异步处理集成事件或后台任务时保留，仅用于审计追踪。</remarks>
    UserId? OnBehalfOf { get; }
}
