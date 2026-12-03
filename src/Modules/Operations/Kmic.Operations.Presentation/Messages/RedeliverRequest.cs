namespace Kmic.Operations.Presentation.Messages;

public sealed record RedeliverRequest(string SourceModule, string MessageType, string Subscription, long FromSeq, long ToSeq);
