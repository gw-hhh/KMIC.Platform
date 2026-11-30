namespace Kmic.BuildingBlocks.Application.Messaging;

/// <summary>带并发版本号的命令结果</summary>
/// <remarks>事务持久化后框架会自动替换为新版本号，处理器返回时按当前值填充即可。</remarks>
public interface IHasConcurrencyVersion
{
    Guid AggregateId { get; }

    long ConcurrencyVersion { get; }

    IHasConcurrencyVersion WithConcurrencyVersion(long version);
}
