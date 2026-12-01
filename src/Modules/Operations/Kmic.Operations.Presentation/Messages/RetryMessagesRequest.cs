using Kmic.Operations.Application.Messages;

namespace Kmic.Operations.Presentation.Messages;

public sealed record RetryMessagesRequest(IReadOnlyList<MessageRef> Messages);
