namespace Kmic.BuildingBlocks.Application.Integration;

/// <summary>单个订阅的收件箱积压概况</summary>
/// <param name="OldestAge">最早未处理消息的滞留时长</param>
public sealed record SubscriptionBacklogInfo(string Subscription, long Pending, TimeSpan OldestAge, long Dead, long Abandoned, long BlockedKeys);
