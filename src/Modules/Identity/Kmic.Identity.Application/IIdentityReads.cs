using Kmic.Identity.Domain.Organization;
using Kmic.Identity.Domain.Roles;
using Kmic.Identity.Domain.Users;

namespace Kmic.Identity.Application;

/// <summary>查询与命令共用的身份数据只读入口，关联导航属性按需加载</summary>
public interface IIdentityReads
{
    IQueryable<User> Users { get; }

    IQueryable<Role> Roles { get; }

    IQueryable<OrgTree> OrgTrees { get; }
}
