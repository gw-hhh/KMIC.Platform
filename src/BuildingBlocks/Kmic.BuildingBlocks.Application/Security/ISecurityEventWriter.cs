namespace Kmic.BuildingBlocks.Application.Security;

/// <summary>安全事件写入器</summary>
/// <remarks>使用独立连接与后台通道写入，业务事务回滚后仍会保留安全记录。</remarks>
public interface ISecurityEventWriter
{
    /// <summary>异步写入安全事件</summary>
    /// <remarks>不阻塞业务主流程且不向外抛异常；后台队列满时丢弃事件并记录指标与告警。</remarks>
    void Write(SecurityEvent securityEvent);
}
