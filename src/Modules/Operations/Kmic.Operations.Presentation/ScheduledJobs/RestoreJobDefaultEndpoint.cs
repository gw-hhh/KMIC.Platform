using System.ComponentModel;
using Kmic.BuildingBlocks.Application.Messaging;
using Kmic.BuildingBlocks.Presentation.Endpoints;
using Kmic.BuildingBlocks.Presentation.Http;
using Kmic.Operations.Application.ScheduledJobs.Restore;

namespace Kmic.Operations.Presentation.ScheduledJobs;

internal sealed class RestoreJobDefaultEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder group) =>
        group.MapPost("/scheduled-jobs/{name}/restore-default", HandleAsync)
            .Sends<RestoreJobDefaultCommand>()
            .WithSummary("恢复定时任务默认设置")
            .WithDescription("清空自定义启停与执行时间并保留记录供追溯，保存后尝试同步调度器。任务已移除或无自定义记录返回 404，版本不符返回 409。");

    private static async Task<IResult> HandleAsync([Description("任务名")] string name, RestoreJobDefaultRequest request, ICommandSender sender, CancellationToken ct) =>
        (await sender.SendAsync(new RestoreJobDefaultCommand(name, request.ExpectedVersion), ct)).ToOk();
}
