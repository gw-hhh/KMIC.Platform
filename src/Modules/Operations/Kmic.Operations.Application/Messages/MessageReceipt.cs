using Kmic.Operations.Domain.Messages;

namespace Kmic.Operations.Application.Messages;

/// <summary>单条消息的重试或放弃结果，单条失败不影响其他消息</summary>
public sealed record MessageReceipt(string Module, MessageBoxKind Box, Guid Id, MessageReceiptStatus Status, string? Reason);
