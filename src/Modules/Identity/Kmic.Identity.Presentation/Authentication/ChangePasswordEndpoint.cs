using Kmic.BuildingBlocks.Application.Messaging;
using Kmic.BuildingBlocks.Presentation.Endpoints;
using Kmic.BuildingBlocks.Presentation.Http;
using Kmic.Identity.Application.Authentication.ChangePassword;

namespace Kmic.Identity.Presentation.Authentication;

internal sealed class ChangePasswordEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder group) =>
        group.MapPost("/auth/change-password", HandleAsync)
            .Sends<ChangePasswordCommand>()
            .WithSummary("修改当前用户密码")
            .WithDescription("成功后仅保留当前会话，其余会话失效；已有密码（含临时密码）须填旧密码，未设密码可留空");

    private static async Task<IResult> HandleAsync(ChangePasswordRequest request, ICommandSender sender, CancellationToken ct) =>
        (await sender.SendAsync(new ChangePasswordCommand(request.OldPassword, request.NewPassword), ct)).ToNoContent();
}
