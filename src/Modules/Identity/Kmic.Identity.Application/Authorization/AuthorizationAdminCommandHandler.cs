using Kmic.BuildingBlocks.Application.Access;
using Kmic.BuildingBlocks.Application.Execution;
using Kmic.BuildingBlocks.Application.Messaging;
using Kmic.BuildingBlocks.Domain.Results;

namespace Kmic.Identity.Application.Authorization;

/// <summary>授权管理命令基类，执行前在事务内复核操作者会话与授权状态</summary>
public abstract class AuthorizationAdminCommandHandler<TCommand, TResponse>(IOperatorRecheck recheck, IExecutionContext execution) : ICommandHandler<TCommand, TResponse>
    where TCommand : ICommand<TResponse>
{
    public async ValueTask<Result<TResponse>> Handle(TCommand command, CancellationToken cancellationToken)
    {
        var access = execution.Access ?? throw new InvalidOperationException("授权管理命令需要已登录的用户身份。");

        // 事务内加锁复核操作者，防止管理权限被并发收回或会话作废后仍继续执行变更
        var rechecked = await recheck.CheckAsync(access, cancellationToken);
        return rechecked.IsFailure ? rechecked.Error : await ExecuteAsync(command, access, cancellationToken);
    }

    /// <summary>操作者校验通过后执行命令</summary>
    protected abstract ValueTask<Result<TResponse>> ExecuteAsync(TCommand command, IAccessContext access, CancellationToken cancellationToken);
}
