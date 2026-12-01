namespace Kmic.Operations.Application.Messages.Instances;

/// <summary>运行实例及其订阅信息</summary>
public sealed record InstanceItem(
    Guid Id,
    string Host,
    string Roles,
    string Build,
    DateTimeOffset StartedAt,
    DateTimeOffset HeartbeatAt,
    bool IsAlive,
    IReadOnlyList<InstanceSubscription> Subscriptions);
