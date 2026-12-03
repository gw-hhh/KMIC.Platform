using Kmic.Operations.Domain.Messages;

namespace Kmic.Operations.Application.Messages.Routes;

/// <summary>订阅路由项</summary>
/// <param name="DeclaredByBuilds">声明该订阅的构建（仅统计存活实例）</param>
public sealed record RouteItem(
    string MessageType,
    string Subscription,
    string Module,
    MessageRouteStatus Status,
    string RegisteredBuild,
    DateTimeOffset RegisteredAt,
    bool NeedsInitialization,
    string? DisplayName,
    string? RetiredReason,
    DateTimeOffset? FinalizedAt,
    Guid? FinalizedBy,
    IReadOnlyList<RouteBuild> DeclaredByBuilds);
