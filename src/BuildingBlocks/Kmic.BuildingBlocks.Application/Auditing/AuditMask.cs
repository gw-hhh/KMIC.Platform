namespace Kmic.BuildingBlocks.Application.Auditing;

/// <summary>审计字段脱敏遮盖方式</summary>
public enum AuditMask
{
    /// <summary>手机号脱敏，保留前 3 位和后 4 位</summary>
    Phone,

    /// <summary>邮箱脱敏，保留第 1 个字符和域名</summary>
    Email,

    /// <summary>证件号脱敏，保留前 3 位和后 4 位</summary>
    IdNumber,

    /// <summary>按内容特征脱敏，供 Personal 分类数据使用</summary>
    Personal,
}
