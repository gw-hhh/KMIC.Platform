using Kmic.BuildingBlocks.Application.Messaging;
using Kmic.BuildingBlocks.Domain.Identifiers;
using Kmic.BuildingBlocks.Presentation.Endpoints;
using Kmic.BuildingBlocks.Presentation.Http;
using Kmic.Identity.Application.Users.Grants.GrantRole;

namespace Kmic.Identity.Presentation.Users;

internal sealed class GrantRoleEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder group) =>
        group.MapPost("/users/{id}/grants", HandleAsync)
            .Sends<GrantRoleCommand>()
            .WithSummary("授予角色")
            .WithDescription("角色与锚点须已启用；不可改自己，授受保护角色时操作者当前角色也须受保护");

    private static async Task<IResult> HandleAsync(UserId id, GrantRoleRequest request, ICommandSender sender, CancellationToken ct) =>
        (await sender.SendAsync(new GrantRoleCommand(id, request.ExpectedVersion, request.RoleId, request.Anchors ?? []), ct)).ToOk();
}
