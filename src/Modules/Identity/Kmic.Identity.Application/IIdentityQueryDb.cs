using Kmic.Identity.Application.SecurityEvents;
using Kmic.Identity.Domain.Sessions;

namespace Kmic.Identity.Application;

public interface IIdentityQueryDb : IIdentityReads
{
    IQueryable<Session> Sessions { get; }

    /// <summary>安全事件只读投影，由框架写入</summary>
    IQueryable<SecurityEventRow> SecurityEvents { get; }
}
