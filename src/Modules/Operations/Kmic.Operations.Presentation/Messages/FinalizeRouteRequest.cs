namespace Kmic.Operations.Presentation.Messages;

public sealed record FinalizeRouteRequest(string MessageType, string Subscription, string Reason, bool AbandonUnfinished = false);
