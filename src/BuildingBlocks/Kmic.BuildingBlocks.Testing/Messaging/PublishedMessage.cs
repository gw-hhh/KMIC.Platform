using Kmic.BuildingBlocks.Application.Integration;

namespace Kmic.BuildingBlocks.Testing.Messaging;

/// <summary>已写入发件箱的消息记录</summary>
public sealed record PublishedMessage<T>(T Message, MessageEnvelope Envelope, Guid? CausationId);
