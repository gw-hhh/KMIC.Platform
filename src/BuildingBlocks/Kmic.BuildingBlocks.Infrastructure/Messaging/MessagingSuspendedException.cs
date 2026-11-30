namespace Kmic.BuildingBlocks.Infrastructure.Messaging;

/// <summary>容量保护拒绝消息写入时抛出的异常</summary>
/// <remarks>命令管道会捕获该异常并回滚事务，对外返回 503 Common.MessagingSuspended</remarks>
public sealed class MessagingSuspendedException : Exception
{
    public MessagingSuspendedException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    public MessagingSuspendedException()
    {
    }

    public MessagingSuspendedException(string message)
        : base(message)
    {
    }
}
