namespace Kmic.BuildingBlocks.Application.Querying;

/// <summary>EF Core 大小写不敏感文本匹配函数，仅限查询表达式内使用</summary>
public static class KmicFunctions
{
    /// <summary>包含文本匹配</summary>
    public static bool ContainsText(string? column, string term) => throw OutsideQuery();

    /// <summary>前缀文本匹配</summary>
    public static bool StartsWithText(string? column, string term) => throw OutsideQuery();

    private static InvalidOperationException OutsideQuery() => new("KmicFunctions 只能在数据库查询中使用。");
}
