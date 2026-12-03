using Kmic.BuildingBlocks.Domain.Identifiers;

namespace Kmic.BuildingBlocks.Application.Execution;

public interface ICurrentUser
{
    /// <summary>当前操作用户 ID，系统身份或匿名请求时为 null</summary>
    UserId? UserId { get; }

    RoleId? RoleId { get; }

    bool IsSystem { get; }

    bool IsImpersonating { get; }

    UserId? ActualUserId { get; }

    SessionId? SessionId { get; }

    /// <summary>触发当前流程的原始操作人，后台任务或集成事件中保留用于审计</summary>
    UserId? OnBehalfOf { get; }
}
