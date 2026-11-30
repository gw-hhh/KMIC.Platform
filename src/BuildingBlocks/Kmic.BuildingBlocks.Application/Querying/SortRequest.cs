namespace Kmic.BuildingBlocks.Application.Querying;

/// <summary>列表排序参数</summary>
/// <param name="Sort">排序字段列表，多个字段以逗号分隔，字段名前加 - 表示降序，例如 -createdAt,number</param>
public sealed record SortRequest(string? Sort = null)
{
    /// <summary>允许同时排序的最大字段数</summary>
    public const int MaxFields = 3;
}
