using Kmic.BuildingBlocks.Application.Authorization;

namespace Kmic.Customer.Application;

/// <summary>Customer 模块权限常量，命名格式为“Customer.资源.动作”，每项须标注 [Permission("显示名")]</summary>
[PermissionGroup("Customer", "客户")]
public static class CustomerPermissions
{
}
