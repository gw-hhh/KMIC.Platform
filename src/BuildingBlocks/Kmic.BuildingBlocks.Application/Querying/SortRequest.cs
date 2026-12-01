namespace Kmic.BuildingBlocks.Application.Querying;

/// <summary>列表排序参数</summary>
/// <param name="Sort">逗号分隔的排序字段，前缀 - 表降序（如 -createdAt,number）</param>
public sealed record SortRequest(string? Sort = null)
{
    /// <summary>允许同时排序的最大字段数</summary>
    public const int MaxFields = 3;
}
