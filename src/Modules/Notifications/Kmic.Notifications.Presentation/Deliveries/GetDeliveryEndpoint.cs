using Kmic.BuildingBlocks.Application.Messaging;
using Kmic.BuildingBlocks.Presentation.Endpoints;
using Kmic.BuildingBlocks.Presentation.Http;
using Kmic.Notifications.Application.Deliveries.Get;
using Kmic.Notifications.Domain.Deliveries;

namespace Kmic.Notifications.Presentation.Deliveries;

internal sealed class GetDeliveryEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder group) =>
        group.MapGet("/deliveries/{id}", HandleAsync)
            .Sends<GetDeliveryQuery>()
            .WithSummary("查询投递详情")
            .WithDescription("含渲染后主题与正文并记读取审计；敏感通知完结或跳过后会清空正文");

    private static async Task<IResult> HandleAsync(DeliveryId id, IQuerySender sender, CancellationToken ct) =>
        (await sender.SendAsync(new GetDeliveryQuery(id), ct)).ToOk();
}
