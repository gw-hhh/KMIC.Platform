using Kmic.BuildingBlocks.Application.Messaging;
using Kmic.BuildingBlocks.Presentation.Endpoints;
using Kmic.BuildingBlocks.Presentation.Http;
using Kmic.Operations.Application.ClientErrors;

namespace Kmic.Operations.Presentation.ClientErrors;

internal sealed class ReportClientErrorsEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder group) =>
        group.MapPost("/client-errors", HandleAsync)
            .Sends<ReportClientErrorsCommand>()
            .WithSummary("批量上报前端错误")
            .WithDescription("接收前端错误上报并仅写入 Kmic.ClientErrors 日志不入库，须改密用户同样可调用。默认每批最多 20 条、每分钟限 30 次；触发 429 后客户端应直接丢弃，切勿附带请求体或查询参数。");

    private static async Task<IResult> HandleAsync(ReportClientErrorsRequest request, ICommandSender sender, CancellationToken ct) =>
        (await sender.SendAsync(new ReportClientErrorsCommand(request.Errors), ct)).ToNoContent();
}
