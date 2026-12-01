using System.ComponentModel;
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
            .WithDescription("作废当前用户的指定登录会话，目标已作废时幂等返回 204。会话不存在、属于他人或为模拟会话时统一返回 404。");

    private static async Task<IResult> HandleAsync([Description("会话 ID")] SessionId id, ICommandSender sender, CancellationToken ct) =>
        (await sender.SendAsync(new RevokeMySessionCommand(id), ct)).ToNoContent();
}
