using Kmic.Operations.Application.Messages;

namespace Kmic.Operations.Presentation.Messages;

public sealed record AbandonMessagesRequest(IReadOnlyList<MessageRef> Messages, string Reason);
