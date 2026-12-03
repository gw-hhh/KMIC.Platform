using Kmic.BuildingBlocks.Application.Messaging;
using Kmic.BuildingBlocks.Presentation.Endpoints;
using Kmic.BuildingBlocks.Presentation.Http;
using Kmic.Configuration.Application.Dictionaries.Items;

namespace Kmic.Configuration.Presentation.Dictionaries;

internal sealed class RenameDictionaryItemEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder group) =>
        group.MapPut("/dictionary-types/{typeCode}/items/{code}", HandleAsync)
            .Sends<RenameDictionaryItemCommand>()
            .WithSummary("修改字典项显示名")
            .WithDescription("仅修改显示名，编码不可更改");

    private static async Task<IResult> HandleAsync(string typeCode, string code, RenameDictionaryItemRequest request, ICommandSender sender, CancellationToken ct) =>
        (await sender.SendAsync(new RenameDictionaryItemCommand(typeCode, request.ExpectedVersion, code, request.Name), ct)).ToOk();
}
