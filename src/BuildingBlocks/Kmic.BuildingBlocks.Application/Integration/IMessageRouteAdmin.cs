using Kmic.BuildingBlocks.Domain.Identifiers;

namespace Kmic.BuildingBlocks.Application.Integration;

/// <summary>订阅路由运维接口，支持终结、重新激活与按区间补投</summary>
public interface IMessageRouteAdmin
{
    /// <summary>终结待终结的订阅路由，此后不再向该订阅投递消息</summary>
    Task<RouteFinalizeResult> FinalizeAsync(
        string messageType, string subscription, UserId by, string reason, bool abandonUnfinished, TimeSpan instanceAliveWithin, CancellationToken ct);

    /// <summary>重新激活已终结订阅，终结期间遗漏消息须通过补投恢复</summary>
    Task<RouteAdminOutcome> ReactivateAsync(string messageType, string subscription, CancellationToken ct);

    /// <summary>按序号区间补投历史消息，已终结订阅须先重新激活</summary>
    Task<RedeliverResult> RedeliverAsync(string sourceModule, string messageType, string subscription, long fromSeq, long toSeq, CancellationToken ct);

    /// <summary>单次补投允许的最大消息条数</summary>
    const int MaxRedeliverRows = 5000;
}
