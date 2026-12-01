namespace Kmic.BuildingBlocks.Contracts.References;

/// <summary>引用信息</summary>
/// <remarks>跨模块引用查询不做数据权限过滤，仅返回展示用基础字段</remarks>
public sealed record ReferenceInfo(Guid Id, string DisplayName, string? Code, ReferenceStatus Status);
