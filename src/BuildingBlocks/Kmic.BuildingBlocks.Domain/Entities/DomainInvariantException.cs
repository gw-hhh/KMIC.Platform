namespace Kmic.BuildingBlocks.Domain.Entities;

/// <summary>领域不变量破坏异常，仅限程序缺陷，业务失败用 Result</summary>
public sealed class DomainInvariantException : Exception
{
    public DomainInvariantException()
    {
    }

    public DomainInvariantException(string message)
        : base(message)
    {
    }

    public DomainInvariantException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
