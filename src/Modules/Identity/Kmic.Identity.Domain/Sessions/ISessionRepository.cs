using Kmic.BuildingBlocks.Domain.Identifiers;
using Kmic.BuildingBlocks.Domain.Repositories;

namespace Kmic.Identity.Domain.Sessions;

public interface ISessionRepository : IRepository<Session, SessionId>
{
    /// <summary>按刷新令牌哈希查找并锁定会话，须在事务中调用</summary>
    Task<Session?> FindByRefreshTokenForUpdateAsync(string tokenHash, CancellationToken ct);

    /// <summary>查询涉及指定用户的未作废会话，包含其发起的模拟会话</summary>
    Task<IReadOnlyList<Session>> ListActiveInvolvingAsync(UserId userId, CancellationToken ct);

    /// <summary>删除早于指定时间到期或作废的会话及刷新令牌，返回删除数</summary>
    Task<int> PurgeEndedAsync(DateTimeOffset before, CancellationToken ct);
}
