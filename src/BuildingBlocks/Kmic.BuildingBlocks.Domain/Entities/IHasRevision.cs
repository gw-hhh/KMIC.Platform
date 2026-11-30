namespace Kmic.BuildingBlocks.Domain.Entities;

/// <summary>标识数据包含业务版本号，例如报价的 V1、V2</summary>
public interface IHasRevision
{
    /// <summary>业务版本号，独立于并发版本号</summary>
    int Revision { get; }
}
