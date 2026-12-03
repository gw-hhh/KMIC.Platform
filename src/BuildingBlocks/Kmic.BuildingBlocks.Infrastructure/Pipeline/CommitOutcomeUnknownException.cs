namespace Kmic.BuildingBlocks.Infrastructure.Pipeline;

/// <summary>事务提交结果未知异常（不得按确定成功或回滚处理）</summary>
public sealed class CommitOutcomeUnknownException : Exception
{
    public CommitOutcomeUnknownException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    public CommitOutcomeUnknownException()
    {
    }

    public CommitOutcomeUnknownException(string message)
        : base(message)
    {
    }
}
