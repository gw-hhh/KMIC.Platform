namespace Kmic.BuildingBlocks.Application.Integration;

/// <summary>被死信阻塞的顺序键</summary>
/// <param name="Waiting">阻塞在最早死信之后等待处理的后续消息数</param>
/// <param name="LastError">最早一条死信的最后错误摘要</param>
public sealed record BlockedKey(string Module, string Subscription, string OrderingKey, long DeadCount, long Waiting, Guid FirstDeadId, string? LastError);
