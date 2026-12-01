namespace Kmic.Operations.Application.Messages.Summary;

/// <summary>单个订阅在收件箱中的积压情况</summary>
/// <param name="Pending">待处理与处理中的消息数</param>
/// <param name="OldestAgeSeconds">最早积压时长（秒），自消息接收起算</param>
public sealed record SubscriptionBacklogItem(string Subscription, long Pending, long OldestAgeSeconds, long Dead, long Abandoned, long BlockedKeys, bool IsRetiring);
