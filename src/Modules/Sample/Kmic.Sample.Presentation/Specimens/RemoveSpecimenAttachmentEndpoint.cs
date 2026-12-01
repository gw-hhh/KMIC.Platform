using System.ComponentModel;
using Kmic.BuildingBlocks.Application.Messaging;
using Kmic.BuildingBlocks.Presentation.Endpoints;
using Kmic.BuildingBlocks.Presentation.Http;
using Kmic.Sample.Application.Specimens.Attachments.Remove;
using Kmic.Sample.Domain.Specimens;
using Microsoft.AspNetCore.Mvc;

namespace Kmic.Sample.Presentation.Specimens;

internal sealed class RemoveSpecimenAttachmentEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder group) =>
        group.MapDelete("/specimens/{id}/attachments/{attachmentId}", HandleAsync)
            .Sends<RemoveSpecimenAttachmentCommand>()
            .WithSummary("移除示例附件")
            .WithDescription("仅负责人可从未关闭示例移除附件。文件无引用后进入保留期，期间可重新关联。");

    private static async Task<IResult> HandleAsync(
        [Description("示例 ID")] SpecimenId id,
        [Description("附件 ID")] SpecimenAttachmentId attachmentId,
        [FromBody] RemoveSpecimenAttachmentRequest request,
        ICommandSender sender,
        CancellationToken ct) =>
        (await sender.SendAsync(new RemoveSpecimenAttachmentCommand(id, attachmentId, request.ExpectedVersion), ct)).ToNoContent();
}
