namespace Kmic.BuildingBlocks.Application.Observability;

/// <summary>订阅在 Inbox 中的积压概况</summary>
/// <param name="OldestAge">最早未处理消息的滞留时长</param>
public sealed record InboxBacklog(string Module, string Subscription, long Pending, TimeSpan OldestAge, long Dead, long BlockedKeys, bool Retiring);
