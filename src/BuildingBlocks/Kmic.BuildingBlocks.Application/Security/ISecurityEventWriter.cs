namespace Kmic.BuildingBlocks.Application.Security;

/// <summary>安全事件写入器，经独立连接异步写入且不随业务事务回滚</summary>
public interface ISecurityEventWriter
{
    /// <summary>异步写入安全事件（不阻塞、不抛异常，队列满时丢弃并告警）</summary>
    void Write(SecurityEvent securityEvent);
}
