using Kmic.BuildingBlocks.Application.Messaging;
using Kmic.BuildingBlocks.Presentation.Endpoints;
using Kmic.BuildingBlocks.Presentation.Http;
using Kmic.Configuration.Application.Features;

namespace Kmic.Configuration.Presentation.Features;

internal sealed class GetFeaturesEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder group) =>
        group.MapGet("/features", HandleAsync)
            .Sends<GetFeaturesQuery>()
            .WithSummary("查询当前开放的功能开关")
            .WithDescription("返回部署配置中已开启的功能开关。开关仅控制前端入口展示，不授予业务权限。");

    private static async Task<IResult> HandleAsync(IQuerySender sender, CancellationToken ct) =>
        (await sender.SendAsync(new GetFeaturesQuery(), ct)).ToOk();
}
