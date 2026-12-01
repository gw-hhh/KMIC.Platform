namespace Kmic.BuildingBlocks.Application.Messaging;

/// <summary>带并发版本号的命令结果，持久化后由框架自动回填新版本号</summary>
public interface IHasConcurrencyVersion
{
    Guid AggregateId { get; }

    long ConcurrencyVersion { get; }

    IHasConcurrencyVersion WithConcurrencyVersion(long version);
}
