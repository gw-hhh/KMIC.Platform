namespace Kmic.BuildingBlocks.Application.Integration;

/// <summary>被死信阻塞的顺序键</summary>
/// <param name="Waiting">排在最早死信后的待处理消息数</param>
/// <param name="LastError">最早死信的最后错误摘要</param>
public sealed record BlockedKey(string Module, string Subscription, string OrderingKey, long DeadCount, long Waiting, Guid FirstDeadId, string? LastError);
