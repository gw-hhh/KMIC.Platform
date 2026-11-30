using Kmic.BuildingBlocks.Application.Access;
using Microsoft.Extensions.DependencyInjection;

namespace Kmic.BuildingBlocks.Application.Execution;

public interface IExecutionScopeFactory
{
    /// <summary>新建独立的异步执行作用域并初始化来源与身份</summary>
    /// <remarks>后台作业以提交人身份执行时，须先重新加载访问上下文再传入，不可沿用过期快照。</remarks>
    AsyncServiceScope CreateScope(CallOrigin origin, ICurrentUser user, IAccessContext? access = null);
}
