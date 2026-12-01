namespace Kmic.Notifications.Application.Channels;

/// <summary>渠道单条发送结果</summary>
public sealed record SendResult(SendOutcome Outcome, string? ProviderMessageId = null, string? Error = null)
{
    public static SendResult Sent(string? providerMessageId = null) => new(SendOutcome.Sent, providerMessageId);

    public static SendResult Transient(string error) => new(SendOutcome.Transient, Error: error);

    public static SendResult Permanent(string error) => new(SendOutcome.Permanent, Error: error);
}
