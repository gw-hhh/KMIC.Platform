using System.ComponentModel;
using Kmic.BuildingBlocks.Application.Messaging;
using Kmic.BuildingBlocks.Presentation.Endpoints;
using Kmic.BuildingBlocks.Presentation.Http;
using Kmic.Configuration.Application.Preferences.Mine;

namespace Kmic.Configuration.Presentation.Preferences;

internal sealed class SetMyPreferenceEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder group) =>
        group.MapPut("/preferences/me/{key}", HandleAsync)
            .Sends<SetMyPreferenceCommand>()
            .WithSummary("保存个人偏好")
            .WithDescription("按当前角色覆盖旧值；偏好族值须为限额内 JSON 对象，只读模拟会话不可操作");

    private static async Task<IResult> HandleAsync([Description("如 Ui.Shell 或 Ui.Table.Sample.Specimens.Main")] string key, SetMyPreferenceRequest request, ICommandSender sender, CancellationToken ct) =>
        (await sender.SendAsync(new SetMyPreferenceCommand(key, request.Value), ct)).ToNoContent();
}
