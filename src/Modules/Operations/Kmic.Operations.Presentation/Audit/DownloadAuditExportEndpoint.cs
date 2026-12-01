using Kmic.BuildingBlocks.Application.Messaging;
using Kmic.BuildingBlocks.Presentation.Endpoints;
using Kmic.BuildingBlocks.Presentation.Http;
using Kmic.Operations.Application.Audit.Export;

namespace Kmic.Operations.Presentation.Audit;

internal sealed class DownloadAuditExportEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder group) =>
        group.MapGet("/audit/exports/{jobId}/file", HandleAsync)
            .Sends<GetAuditExportFileQuery>()
            .WithSummary("下载审计导出文件")
            .WithDescription("记读取审计，下载他人导出须作业管理权限；未完成返回可重试 409，失败/取消 422，无权或不存在 404");

    private static async Task<IResult> HandleAsync(Guid jobId, IQuerySender sender, CancellationToken ct)
    {
        var result = await sender.SendAsync(new GetAuditExportFileQuery(jobId), ct);
        return result.IsSuccess ? FileResults.Stream(result.Value, inline: false) : result.ToOk();
    }
}
