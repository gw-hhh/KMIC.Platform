using Kmic.BuildingBlocks.Application.Messaging;
using Kmic.BuildingBlocks.Presentation.Endpoints;
using Kmic.BuildingBlocks.Presentation.Http;
using Kmic.Operations.Application.Messages.Routes;

namespace Kmic.Operations.Presentation.Messages;

internal sealed class FinalizeRouteEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder group) =>
        group.MapPost("/messages/routes/finalize", HandleAsync)
            .Sends<FinalizeRouteCommand>()
            .WithSummary("终结订阅")
            .WithDescription("仅限“待终结”订阅，停止投递且旧构建不自动恢复；有活跃声明实例或处理中消息时拒绝，未完成消息可选一并放弃");

    private static async Task<IResult> HandleAsync(FinalizeRouteRequest request, ICommandSender sender, CancellationToken ct) =>
        (await sender.SendAsync(new FinalizeRouteCommand(request.MessageType, request.Subscription, request.Reason, request.AbandonUnfinished), ct)).ToOk();
}
