namespace Kmic.BuildingBlocks.Application.Querying;

/// <summary>游标分页配置</summary>
public sealed class CursorOptions
{
    public const string Section = "Kmic:Paging";

    /// <summary>游标签名密钥，须为 Base64 编码且解码后不少于 32 字节</summary>
    /// <remarks>禁止将密钥写入配置文件，多实例集群部署须配置相同密钥以保证游标互通。</remarks>
    public string? SigningKey { get; init; }
}
