using Kmic.BuildingBlocks.Application.Messaging;
using Kmic.BuildingBlocks.Presentation.Endpoints;
using Kmic.BuildingBlocks.Presentation.Http;
using Kmic.Notifications.Application.Templates.List;

namespace Kmic.Notifications.Presentation.Templates;

internal sealed class ListTemplatesEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder group) =>
        group.MapGet("/templates", HandleAsync)
            .Sends<ListTemplatesQuery>()
            .WithSummary("查询全部通知模板")
            .WithDescription("含渠道、状态、已选发布版本与发布时间；未选版本时沿用代码内置内容");

    private static async Task<IResult> HandleAsync(IQuerySender sender, CancellationToken ct) =>
        (await sender.SendAsync(new ListTemplatesQuery(), ct)).ToOk();
}
