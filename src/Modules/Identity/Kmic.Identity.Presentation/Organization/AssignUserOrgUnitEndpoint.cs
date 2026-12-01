using Kmic.BuildingBlocks.Application.Messaging;
using Kmic.BuildingBlocks.Domain.Identifiers;
using Kmic.BuildingBlocks.Presentation.Endpoints;
using Kmic.BuildingBlocks.Presentation.Http;
using Kmic.Identity.Application.Organization.AssignUser;

namespace Kmic.Identity.Presentation.Organization;

internal sealed class AssignUserOrgUnitEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder group) =>
        group.MapPut("/users/{id}/org-unit", HandleAsync)
            .Sends<AssignUserOrgUnitCommand>()
            .WithSummary("设置用户所属组织")
            .WithDescription("未设角色锚点时作“本组织及下级”数据范围起点；不影响已有业务数据归属");

    private static async Task<IResult> HandleAsync(UserId id, AssignUserOrgUnitRequest request, ICommandSender sender, CancellationToken ct) =>
        (await sender.SendAsync(new AssignUserOrgUnitCommand(id, request.ExpectedVersion, request.OrgUnitId), ct)).ToOk();
}
