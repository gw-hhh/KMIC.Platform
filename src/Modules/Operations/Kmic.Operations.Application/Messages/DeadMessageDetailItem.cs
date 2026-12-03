using System.Text.Json;
using Kmic.Operations.Domain.Messages;

namespace Kmic.Operations.Application.Messages;

/// <summary>死信或已放弃消息详情</summary>
/// <param name="Payload">敏感消息时为空</param>
public sealed record DeadMessageDetailItem(DeadMessageItem Message, MessageState State, JsonElement? Payload, JsonElement Headers);
