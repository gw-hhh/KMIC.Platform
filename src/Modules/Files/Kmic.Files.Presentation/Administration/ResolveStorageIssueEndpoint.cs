using Kmic.BuildingBlocks.Application.Messaging;
using Kmic.BuildingBlocks.Presentation.Endpoints;
using Kmic.BuildingBlocks.Presentation.Http;
using Kmic.Files.Application.Administration;
using Kmic.Files.Domain.Files;

namespace Kmic.Files.Presentation.Administration;

internal sealed class ResolveStorageIssueEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder group) =>
        group.MapPost("/storage-issues/{id}/resolve", HandleAsync)
            .Sends<ResolveStorageIssueCommand>()
            .WithSummary("标记存储问题已解决")
            .WithDescription("仅登记处理结果不执行还原，说明必填；已解决问题校验版本后幂等返回");

    private static async Task<IResult> HandleAsync(StorageIssueId id, ResolveStorageIssueRequest request, ICommandSender sender, CancellationToken ct) =>
        (await sender.SendAsync(new ResolveStorageIssueCommand(id, request.Note, request.ExpectedVersion), ct)).ToOk();
}
