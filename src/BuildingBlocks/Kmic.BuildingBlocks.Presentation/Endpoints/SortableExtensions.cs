using Kmic.BuildingBlocks.Application.Querying;

namespace Kmic.BuildingBlocks.Presentation.Endpoints;

public static class SortableExtensions
{
    /// <summary>声明允许的排序字段并导出到 OpenAPI</summary>
    public static RouteHandlerBuilder Sortable<T>(this RouteHandlerBuilder builder, SortMap<T> sortMap)
    {
        ArgumentNullException.ThrowIfNull(builder);
        ArgumentNullException.ThrowIfNull(sortMap);

        return builder.WithMetadata(new SortableMetadata(sortMap.Fields, sortMap.DefaultSort));
    }
}
