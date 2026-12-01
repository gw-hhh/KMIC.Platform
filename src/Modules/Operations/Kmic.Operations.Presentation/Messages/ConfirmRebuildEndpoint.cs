using Kmic.BuildingBlocks.Application.Messaging;
using Kmic.BuildingBlocks.Presentation.Endpoints;
using Kmic.BuildingBlocks.Presentation.Http;
using Kmic.Operations.Application.Messages.Rebuilds;

namespace Kmic.Operations.Presentation.Messages;

internal sealed class ConfirmRebuildEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder group) =>
        group.MapPost("/messages/rebuilds/confirm", HandleAsync)
            .Sends<ConfirmRebuildCommand>()
            .WithSummary("确认读模型重建收尾")
            .WithDescription("核实源端确无缺失行后调度作业置为终态；无待确认任务返回 409");

    private static async Task<IResult> HandleAsync(RebuildRequest request, ICommandSender sender, CancellationToken ct) =>
        (await sender.SendAsync(new ConfirmRebuildCommand(request.Subscription), ct)).ToNoContent();
}
