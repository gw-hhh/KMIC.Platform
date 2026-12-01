using Kmic.BuildingBlocks.Application.Messaging;
using Kmic.BuildingBlocks.Presentation.Endpoints;
using Kmic.BuildingBlocks.Presentation.Http;
using Kmic.Configuration.Application.Dictionaries.Items;

namespace Kmic.Configuration.Presentation.Dictionaries;

internal sealed class EnableDictionaryItemEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder group) =>
        group.MapPost("/dictionary-types/{typeCode}/items/{code}/enable", HandleAsync)
            .Sends<EnableDictionaryItemCommand>()
            .WithSummary("启用字典项")
            .WithDescription("有父项时，父项必须已启用。");

    private static async Task<IResult> HandleAsync(string typeCode, string code, DictionaryItemVersionRequest request, ICommandSender sender, CancellationToken ct) =>
        (await sender.SendAsync(new EnableDictionaryItemCommand(typeCode, request.ExpectedVersion, code), ct)).ToOk();
}
