using Kmic.BuildingBlocks.Application.Messaging;
using Kmic.BuildingBlocks.Presentation.Endpoints;
using Kmic.BuildingBlocks.Presentation.Http;
using Kmic.Operations.Application.ScheduledJobs.RunNow;

namespace Kmic.Operations.Presentation.ScheduledJobs;

internal sealed class RunJobNowEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder group) =>
        group.MapPost("/scheduled-jobs/{name}/run", HandleAsync)
            .Sends<RunJobNowCommand>()
            .WithSummary("手动触发一次定时任务")
            .WithDescription("立即排队执行（不等待完成），已停用任务亦可触发；运行中、即将触发或已排队返回 409");

    private static async Task<IResult> HandleAsync(string name, ICommandSender sender, CancellationToken ct) =>
        (await sender.SendAsync(new RunJobNowCommand(name), ct)).ToNoContent();
}
