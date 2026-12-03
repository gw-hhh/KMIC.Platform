using Kmic.BuildingBlocks.Application.Messaging;
using Kmic.BuildingBlocks.Presentation.Endpoints;
using Kmic.BuildingBlocks.Presentation.Http;
using Kmic.Configuration.Application.Preferences.Mine;

namespace Kmic.Configuration.Presentation.Preferences;

internal sealed class ResetMyPreferenceEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder group) =>
        group.MapPost("/preferences/me/{key}/reset", HandleAsync)
            .Sends<ResetMyPreferenceCommand>()
            .WithSummary("重置个人偏好")
            .WithDescription("清除当前角色个人设置后回退角色、系统或默认值，无设置时不改动；只读模拟会话不可操作");

    private static async Task<IResult> HandleAsync(string key, ICommandSender sender, CancellationToken ct) =>
        (await sender.SendAsync(new ResetMyPreferenceCommand(key), ct)).ToNoContent();
}
