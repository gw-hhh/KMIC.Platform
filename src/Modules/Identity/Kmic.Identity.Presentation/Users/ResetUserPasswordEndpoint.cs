using Kmic.BuildingBlocks.Application.Messaging;
using Kmic.BuildingBlocks.Domain.Identifiers;
using Kmic.BuildingBlocks.Presentation.Endpoints;
using Kmic.BuildingBlocks.Presentation.Http;
using Kmic.Identity.Application.Users.ResetPassword;

namespace Kmic.Identity.Presentation.Users;

internal sealed class ResetUserPasswordEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder group) =>
        group.MapPost("/users/{id}/reset-password", HandleAsync)
            .Sends<ResetUserPasswordCommand>()
            .NoStore()
            .WithSummary("重置用户密码")
            .WithDescription("返回一次性临时密码，全部会话失效且下次须改密；重复提交覆盖旧密；目标含受保护角色时操作者也须受保护");

    private static async Task<IResult> HandleAsync(UserId id, ICommandSender sender, CancellationToken ct) =>
        (await sender.SendAsync(new ResetUserPasswordCommand(id), ct)).ToOk();
}
