using Kmic.BuildingBlocks.Domain.Results;

namespace Kmic.BuildingBlocks.Application.Authorization;

public interface IResourceActionBuilder<TResource, in TAction>
{
    /// <summary>声明可执行的资源动作及其所需权限</summary>
    /// <param name="action">资源动作枚举或标识</param>
    /// <param name="permission">执行该动作所需的权限点编码</param>
    /// <param name="state">状态前置校验委托（例如状态机 CanFire），无状态限制时传 null</param>
    /// <param name="readOnly">是否允许在只读模拟会话中执行</param>
    void Action(TAction action, string permission, Func<TResource, Result>? state = null, bool readOnly = false);
}
