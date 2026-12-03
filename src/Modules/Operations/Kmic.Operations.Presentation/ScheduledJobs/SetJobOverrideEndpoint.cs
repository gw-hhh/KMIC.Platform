using Kmic.BuildingBlocks.Application.Messaging;
using Kmic.BuildingBlocks.Presentation.Endpoints;
using Kmic.BuildingBlocks.Presentation.Http;
using Kmic.Operations.Application.ScheduledJobs.Set;

namespace Kmic.Operations.Presentation.ScheduledJobs;

internal sealed class SetJobOverrideEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder group) =>
        group.MapPut("/scheduled-jobs/{name}/override", HandleAsync)
            .Sends<SetJobOverrideCommand>()
            .WithSummary("修改定时任务启停与执行时间")
            .WithDescription("全量替换，传 null 沿用代码默认；保存后同步调度器，失败不回滚，状态以列表 inSync 为准");

    private static async Task<IResult> HandleAsync(string name, SetJobOverrideRequest request, ICommandSender sender, CancellationToken ct) =>
        (await sender.SendAsync(new SetJobOverrideCommand(name, request.Enabled, request.Cron, request.ExpectedVersion), ct)).ToOk();
}
