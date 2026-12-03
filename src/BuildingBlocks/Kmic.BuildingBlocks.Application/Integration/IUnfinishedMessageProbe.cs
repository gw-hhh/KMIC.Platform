namespace Kmic.BuildingBlocks.Application.Integration;

/// <summary>未完成消息探针，限命令处理器内探测对象是否仍被在途消息引用</summary>
public interface IUnfinishedMessageProbe
{
    /// <summary>查询仍被指定类型未完成消息引用的对象 ID 集合</summary>
    Task<IReadOnlySet<Guid>> FindSubjectsAsync(string messageType, IReadOnlyCollection<Guid> subjectIds, CancellationToken ct);
}
