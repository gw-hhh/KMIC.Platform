namespace Kmic.Operations.Application.Messages.Summary;

/// <summary>单模块消息积压</summary>
public sealed record ModuleBacklogItem(string Module, OutboxBacklogItem Outbox, IReadOnlyList<SubscriptionBacklogItem> Subscriptions);
