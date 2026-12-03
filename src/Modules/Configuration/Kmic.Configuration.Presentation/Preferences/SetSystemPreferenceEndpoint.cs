using Kmic.BuildingBlocks.Application.Messaging;
using Kmic.BuildingBlocks.Presentation.Endpoints;
using Kmic.BuildingBlocks.Presentation.Http;
using Kmic.Configuration.Application.Preferences.Layers;

namespace Kmic.Configuration.Presentation.Preferences;

internal sealed class SetSystemPreferenceEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder group) =>
        group.MapPut("/preferences/{key}/layers/system", HandleAsync)
            .Sends<SetPreferenceLayerCommand>()
            .WithSummary("设置系统级偏好")
            .WithDescription("要求偏好允许系统层设置；有效个人或角色设置仍优先");

    private static async Task<IResult> HandleAsync(string key, SetPreferenceLayerRequest request, ICommandSender sender, CancellationToken ct) =>
        (await sender.SendAsync(new SetPreferenceLayerCommand(key, null, request.Value, request.ExpectedVersion), ct)).ToOk();
}
