using Kmic.BuildingBlocks.Application.Messaging;
using Kmic.BuildingBlocks.Application.Querying;
using Kmic.BuildingBlocks.Presentation.Endpoints;
using Kmic.BuildingBlocks.Presentation.Http;
using Kmic.Operations.Application.Audit.List;

namespace Kmic.Operations.Presentation.Audit;

internal sealed class ListAuditEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder group) =>
        group.MapGet("/audit", HandleAsync)
            .Sends<ListAuditQuery>()
            .WithSummary("查询审计记录")
            .WithDescription("时间倒序游标分页（after 传 nextCursor），时间范围必填且最长 93 天；不限数据范围，记读取审计");

    private static async Task<IResult> HandleAsync([AsParameters] ListAuditRequest request, IQuerySender sender, CancellationToken ct) =>
        (await sender.SendAsync(
            new ListAuditQuery(
                request.From,
                request.To,
                request.ActorUserId,
                request.ActualUserId,
                request.Module,
                request.Action,
                request.ResourceType,
                request.ResourceId,
                new CursorRequest(request.After, request.Limit)),
            ct)).ToOk();
}
