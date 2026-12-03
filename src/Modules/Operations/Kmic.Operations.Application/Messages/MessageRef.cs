using Kmic.Operations.Domain.Messages;

namespace Kmic.Operations.Application.Messages;

/// <summary>待重试或放弃的消息标识</summary>
public sealed record MessageRef(string Module, MessageBoxKind Box, Guid Id);
