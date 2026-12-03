using Kmic.BuildingBlocks.Application.Messaging;
using Kmic.BuildingBlocks.Presentation.Endpoints;
using Kmic.BuildingBlocks.Presentation.Http;
using Kmic.Notifications.Application.Templates.Preview;

namespace Kmic.Notifications.Presentation.Templates;

internal sealed class PreviewTemplateEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder group) =>
        group.MapPost("/templates/{key}/preview", HandleAsync)
            .Sends<PreviewTemplateQuery>()
            .WithSummary("预览模板内容的渲染结果")
            .WithDescription("仅渲染不保存；渲染失败仍返回 200 并在 error 说明原因，参数错误或无模板返回对应错误码");

    private static async Task<IResult> HandleAsync(string key, PreviewTemplateRequest request, IQuerySender sender, CancellationToken ct) =>
        (await sender.SendAsync(new PreviewTemplateQuery(key, request.Channel, request.Subject, request.Body, request.Model), ct)).ToOk();
}
