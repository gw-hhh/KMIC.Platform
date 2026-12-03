using Kmic.BuildingBlocks.Application.Messaging;
using Kmic.BuildingBlocks.Domain.Identifiers;
using Kmic.BuildingBlocks.Presentation.Endpoints;
using Kmic.BuildingBlocks.Presentation.Http;
using Kmic.Identity.Application.Roles.SetPermissions;

namespace Kmic.Identity.Presentation.Roles;

internal sealed class SetRolePermissionsEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder group) =>
        group.MapPut("/roles/{id}/permissions", HandleAsync)
            .Sends<SetRolePermissionsCommand>()
            .WithSummary("替换角色权限")
            .WithDescription("全量覆盖，仅接受权限目录已声明编码；内置系统管理员不可修改");

    private static async Task<IResult> HandleAsync(RoleId id, SetRolePermissionsRequest request, ICommandSender sender, CancellationToken ct) =>
        (await sender.SendAsync(new SetRolePermissionsCommand(id, request.ExpectedVersion, request.Permissions), ct)).ToOk();
}
