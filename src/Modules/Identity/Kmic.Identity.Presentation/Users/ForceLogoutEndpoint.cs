using Kmic.BuildingBlocks.Application.Messaging;
using Kmic.BuildingBlocks.Domain.Identifiers;
using Kmic.BuildingBlocks.Presentation.Endpoints;
using Kmic.BuildingBlocks.Presentation.Http;
using Kmic.Identity.Application.Users.ForceLogout;

namespace Kmic.Identity.Presentation.Users;

internal sealed class ForceLogoutEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder group) =>
        group.MapPost("/users/{id}/force-logout", HandleAsync)
            .Sends<ForceLogoutCommand>()
            .WithSummary("强制下线")
            .WithDescription("作废指定或全部会话（含模拟会话）；不可操作自己，目标含受保护角色时操作者也须受保护");

    private static async Task<IResult> HandleAsync(UserId id, ForceLogoutRequest request, ICommandSender sender, CancellationToken ct) =>
        (await sender.SendAsync(new ForceLogoutCommand(id, request.SessionId), ct)).ToOk();
}
