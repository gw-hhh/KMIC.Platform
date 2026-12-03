using Kmic.BuildingBlocks.Application.Messaging;
using Kmic.BuildingBlocks.Contracts.Messaging;

namespace Kmic.BuildingBlocks.Application.Integration;

public interface IMessagingBuilder
{
    /// <summary>订阅集成消息并映射为本模块命令（系统身份执行）</summary>
    /// <remarks>订阅名称会持久化至收件箱，上线后不可更改</remarks>
    void Subscribe<TMessage, TCommand>(string name, Func<TMessage, MessageEnvelope, TCommand> map, Action<SubscriptionOptions>? configure = null)
        where TMessage : class, IIntegrationMessage
        where TCommand : ICommand;

    /// <summary>声明订阅待终结，处理逻辑可移除但须保留本声明至路由终结</summary>
    void Retired(string name, string reason);
}
