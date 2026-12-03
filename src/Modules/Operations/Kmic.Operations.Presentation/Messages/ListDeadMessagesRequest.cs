using System.ComponentModel;

namespace Kmic.Operations.Presentation.Messages;

/// <param name="Box">Outbox 或 Inbox</param>
/// <param name="After">翻页游标，首页不传</param>
public sealed record ListDeadMessagesRequest(
    string? Module,
    string? Box,
    string? Subscription,
    string? MessageType,
    string? After,
    [property: DefaultValue(50)] int Limit = 50);
