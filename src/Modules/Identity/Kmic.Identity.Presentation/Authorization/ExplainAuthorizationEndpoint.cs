using Kmic.BuildingBlocks.Application.Messaging;
using Kmic.BuildingBlocks.Presentation.Endpoints;
using Kmic.BuildingBlocks.Presentation.Http;
using Kmic.Identity.Application.Authorization.Explain;

namespace Kmic.Identity.Presentation.Authorization;

internal sealed class ExplainAuthorizationEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder group) =>
        group.MapGet("/authorization/explain", HandleAsync)
            .Sends<ExplainAuthorizationQuery>()
            .WithSummary("授权诊断")
            .WithDescription("诊断角色有效权限与登录可行性，传 scopeObject 时返回数据范围与可见组织数，记读取审计；用户/角色不存在 404，范围无效 400");

    private static async Task<IResult> HandleAsync([AsParameters] ExplainAuthorizationRequest request, IQuerySender sender, CancellationToken ct) =>
        (await sender.SendAsync(new ExplainAuthorizationQuery(request.UserId, request.RoleId, request.ScopeObject), ct)).ToOk();
}
