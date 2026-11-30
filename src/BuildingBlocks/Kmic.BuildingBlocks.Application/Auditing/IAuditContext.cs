namespace Kmic.BuildingBlocks.Application.Auditing;

/// <summary>审计补充上下文</summary>
public interface IAuditContext
{
    /// <summary>记录额外的操作目标，例如导出操作涉及的数据集</summary>
    void AddTarget(string resourceType, Guid resourceId);

    /// <summary>记录额外的审计说明信息，例如导出筛选条件</summary>
    /// <remarks>禁止写入密码、令牌等敏感数据。</remarks>
    void Add(string key, string value);
}
