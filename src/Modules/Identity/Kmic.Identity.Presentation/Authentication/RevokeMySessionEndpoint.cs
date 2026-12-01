using Kmic.BuildingBlocks.Application.Messaging;
using Kmic.BuildingBlocks.Domain.Identifiers;
using Kmic.BuildingBlocks.Presentation.Endpoints;
using Kmic.BuildingBlocks.Presentation.Http;
using Kmic.Identity.Application.Authentication.MySessions;

namespace Kmic.Identity.Presentation.Authentication;

internal sealed class RevokeMySessionEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder group) =>
        group.MapDelete("/me/sessions/{id}", HandleAsync)
            .Sends<RevokeMySessionCommand>()
            .WithSummary("结束当前用户的登录会话")
            .WithDescription("目标已作废时幂等返回 204；不存在、属他人或模拟会话均返回 404");

    private static async Task<IResult> HandleAsync(SessionId id, ICommandSender sender, CancellationToken ct) =>
        (await sender.SendAsync(new RevokeMySessionCommand(id), ct)).ToNoContent();
}
