using Kmic.BuildingBlocks.Application.Messaging;
using Kmic.BuildingBlocks.Contracts.Messaging;

namespace Kmic.BuildingBlocks.Application.Integration;

public interface IMessagingBuilder
{
    /// <summary>订阅集成消息，并在接收后映射为本模块命令以系统身份执行</summary>
    /// <remarks>订阅名称会持久化至收件箱，上线后不可更改。</remarks>
    void Subscribe<TMessage, TCommand>(string name, Func<TMessage, MessageEnvelope, TCommand> map, Action<SubscriptionOptions>? configure = null)
        where TMessage : class, IIntegrationMessage
        where TCommand : ICommand;

    /// <summary>声明订阅已停用并标记为待终结</summary>
    /// <remarks>对应的处理逻辑可移除，但本声明须保留至路由终结完成。</remarks>
    void Retired(string name, string reason);
}
