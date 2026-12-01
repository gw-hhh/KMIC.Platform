using Kmic.BuildingBlocks.Domain.Results;

namespace Kmic.BuildingBlocks.Application.Authorization;

public interface IResourceActionBuilder<TResource, in TAction>
{
    /// <summary>声明可执行的资源动作及其所需权限</summary>
    /// <param name="state">状态前置校验委托，无状态限制时传 null</param>
    /// <param name="readOnly">是否允许在只读模拟会话中执行</param>
    void Action(TAction action, string permission, Func<TResource, Result>? state = null, bool readOnly = false);
}
