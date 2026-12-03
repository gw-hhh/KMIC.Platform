using Kmic.BuildingBlocks.Application.Messaging;
using Kmic.BuildingBlocks.Presentation.Authentication;
using Kmic.BuildingBlocks.Presentation.Endpoints;
using Kmic.BuildingBlocks.Presentation.Http;
using Kmic.Identity.Application.Authentication.SwitchRole;

namespace Kmic.Identity.Presentation.Authentication;

internal sealed class SwitchRoleEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder group) =>
        group.MapPost("/auth/switch-role", HandleAsync)
            .Sends<SwitchRoleCommand>()
            .NoStore()
            .AllowWhenRoleUnavailable()
            .WithSummary("切换当前角色")
            .WithDescription("仅限已获授的启用角色，当前角色不可用时仍可重选；令牌与会话角色不符或模拟会话禁止切换");

    private static async Task<IResult> HandleAsync(SwitchRoleRequest request, ICommandSender sender, CancellationToken ct) =>
        (await sender.SendAsync(new SwitchRoleCommand(request.RoleId), ct)).ToOk();
}
