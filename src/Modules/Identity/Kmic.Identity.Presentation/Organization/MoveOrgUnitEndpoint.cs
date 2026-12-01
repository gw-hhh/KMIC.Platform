using Kmic.BuildingBlocks.Application.Messaging;
using Kmic.BuildingBlocks.Domain.Identifiers;
using Kmic.BuildingBlocks.Presentation.Endpoints;
using Kmic.BuildingBlocks.Presentation.Http;
using Kmic.Identity.Application.Organization.Move;

namespace Kmic.Identity.Presentation.Organization;

internal sealed class MoveOrgUnitEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder group) =>
        group.MapPost("/org-units/{id}/move", HandleAsync)
            .Sends<MoveOrgUnitCommand>()
            .WithSummary("移动组织单元")
            .WithDescription("跨上级移至新同级末尾，同级不重排；禁移入自身或下级，根单元不可移");

    private static async Task<IResult> HandleAsync(OrgUnitId id, MoveOrgUnitRequest request, ICommandSender sender, CancellationToken ct) =>
        (await sender.SendAsync(new MoveOrgUnitCommand(request.ExpectedVersion, id, request.NewParentId), ct)).ToOk();
}
