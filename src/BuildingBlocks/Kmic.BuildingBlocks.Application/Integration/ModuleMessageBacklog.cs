namespace Kmic.BuildingBlocks.Application.Integration;

/// <summary>模块消息积压概况，汇总发件箱及各收件箱订阅积压</summary>
public sealed record ModuleMessageBacklog(string Module, OutboxBacklogInfo Outbox, IReadOnlyList<SubscriptionBacklogInfo> Subscriptions);
