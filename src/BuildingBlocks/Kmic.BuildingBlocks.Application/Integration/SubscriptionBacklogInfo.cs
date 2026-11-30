namespace Kmic.BuildingBlocks.Application.Integration;

/// <summary>单个订阅的收件箱积压概况</summary>
/// <param name="OldestAge">最早滞留时长，自未处理消息接收起算</param>
public sealed record SubscriptionBacklogInfo(string Subscription, long Pending, TimeSpan OldestAge, long Dead, long Abandoned, long BlockedKeys);
