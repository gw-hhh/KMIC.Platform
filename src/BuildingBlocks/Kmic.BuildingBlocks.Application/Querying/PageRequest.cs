namespace Kmic.BuildingBlocks.Application.Querying;

/// <summary>页码分页参数，页码从 1 起算，每页数量范围 1 至 <see cref="MaxPageSize"/></summary>
public sealed record PageRequest(int Page = 1, int PageSize = PageRequest.DefaultPageSize)
{
    public const int DefaultPageSize = 20;

    public const int MaxPageSize = 200;
}
