namespace Kmic.BuildingBlocks.Application.Querying;

/// <summary>游标分页结果页</summary>
/// <param name="NextCursor">下一页游标，到达末页时为 null</param>
public sealed record CursorPage<T>(IReadOnlyList<T> Items, string? NextCursor);
