using Kmic.Operations.Domain.Messages;

namespace Kmic.Operations.Application.Messages;

/// <summary>死信列表项</summary>
public sealed record DeadMessageItem(
    Guid Id,
    MessageBoxKind Box,
    string Module,
    string? Subscription,
    Guid MessageId,
    string MessageType,
    int SchemaVersion,
    DateTimeOffset OccurredAt,
    int Attempts,
    string? LastError);
