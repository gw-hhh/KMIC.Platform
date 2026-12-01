namespace Kmic.Operations.Application.Messages.Blocked;

/// <summary>被死信阻塞的顺序键</summary>
/// <param name="Waiting">等待最早死信处理完成的阻塞消息数</param>
public sealed record BlockedKeyItem(string Module, string Subscription, string OrderingKey, long DeadCount, long Waiting, Guid FirstDeadId, string? LastError);
