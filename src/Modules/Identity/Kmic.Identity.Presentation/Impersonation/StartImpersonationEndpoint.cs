using System.ComponentModel;
using Kmic.BuildingBlocks.Application.Messaging;
using Kmic.BuildingBlocks.Domain.Identifiers;
using Kmic.BuildingBlocks.Presentation.Endpoints;
using Kmic.BuildingBlocks.Presentation.Http;
using Kmic.Identity.Application.Impersonation.Start;

namespace Kmic.Identity.Presentation.Impersonation;

internal sealed class StartImpersonationEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder group) =>
        group.MapPost("/users/{id}/impersonation", HandleAsync)
            .Sends<StartImpersonationCommand>()
            .NoStore()
            .WithSummary("开始模拟身份")
            .WithDescription("为目标用户开启独立的模拟会话而不影响原会话，仅返回访问令牌；默认只读，具备模拟写入权限时可修改数据。禁止模拟自己、系统账号、受保护角色持有人，也不允许二次模拟。");

    private static async Task<IResult> HandleAsync([Description("被模拟的用户 ID")] UserId id, StartImpersonationRequest request, HttpContext http, ICommandSender sender, CancellationToken ct) =>
        (await sender.SendAsync(new StartImpersonationCommand(id, request.RoleId, request.Reason, http.Connection.RemoteIpAddress?.ToString(), http.Request.Headers.UserAgent.ToString()), ct)).ToOk();
}
