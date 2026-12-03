using Kmic.BuildingBlocks.Domain.Results;

namespace Kmic.BuildingBlocks.Application.Messaging;

/// <summary>命令发送器，命令处理器禁止注入或在命令内嵌套发送</summary>
public interface ICommandSender
{
    ValueTask<Result> SendAsync(ICommand command, CancellationToken ct);

    ValueTask<Result<TResponse>> SendAsync<TResponse>(ICommand<TResponse> command, CancellationToken ct);
}
