using Kmic.BuildingBlocks.Application.Messaging;
using Kmic.BuildingBlocks.Domain.Identifiers;
using Kmic.BuildingBlocks.Presentation.Endpoints;
using Kmic.BuildingBlocks.Presentation.Http;
using Kmic.Identity.Application.Users.Get;

namespace Kmic.Identity.Presentation.Users;

internal sealed class GetUserEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder group) =>
        group.MapGet("/users/{id}", HandleAsync)
            .Sends<GetUserQuery>()
            .WithSummary("查询用户详情")
            .WithDescription("含资料、角色授予与组织锚点、登录限制截止时间、有效会话数、版本号及可用操作");

    private static async Task<IResult> HandleAsync(UserId id, IQuerySender sender, CancellationToken ct) =>
        (await sender.SendAsync(new GetUserQuery(id), ct)).ToOk();
}
