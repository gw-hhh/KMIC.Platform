using Kmic.BuildingBlocks.Application.Access;
using Kmic.BuildingBlocks.Domain.Results;

namespace Kmic.Identity.Application.Authorization;

/// <summary>授权管理命令执行前复核操作者状态，须在命令事务内调用</summary>
public interface IOperatorRecheck
{
    /// <summary>加锁复核会话、用户、授予与授权版本；不一致时返回 AuthorizationChanged</summary>
    Task<Result> CheckAsync(IAccessContext access, CancellationToken ct);
}
