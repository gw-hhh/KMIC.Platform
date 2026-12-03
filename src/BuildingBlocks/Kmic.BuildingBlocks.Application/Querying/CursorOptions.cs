namespace Kmic.BuildingBlocks.Application.Querying;

/// <summary>游标分页配置</summary>
public sealed class CursorOptions
{
    public const string Section = "Kmic:Paging";

    /// <summary>游标签名密钥（Base64，解码后至少 32 字节）</summary>
    /// <remarks>禁写进配置文件，多实例集群须配置相同密钥以保证游标互通</remarks>
    public string? SigningKey { get; init; }
}
