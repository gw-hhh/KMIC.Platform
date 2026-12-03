using Kmic.BuildingBlocks.Application.Messaging;
using Kmic.BuildingBlocks.Presentation.Endpoints;
using Kmic.BuildingBlocks.Presentation.Http;
using Kmic.Notifications.Application.Captured.Get;
using Kmic.Notifications.Domain.Captured;

namespace Kmic.Notifications.Presentation.Captured;

internal sealed class GetCapturedEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder group) =>
        group.MapGet("/captured/{id}", HandleAsync)
            .Sends<GetCapturedQuery>()
            .WithSummary("查询捕获内容详情")
            .WithDescription("含正文（可能含验证码）并记读取审计；未开捕获或不存在返回 404");

    private static async Task<IResult> HandleAsync(CapturedMessageId id, IQuerySender sender, CancellationToken ct) =>
        (await sender.SendAsync(new GetCapturedQuery(id), ct)).ToOk();
}
