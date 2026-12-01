namespace Kmic.BuildingBlocks.Infrastructure.Files;

/// <summary>S3 兼容存储连接配置</summary>
public sealed class S3FileStorageOptions
{
    /// <summary>S3 服务端点（生产填 OSS 内网地址，测试填 MinIO）</summary>
    public string ServiceUrl { get; set; } = "";

    /// <summary>私有存储桶名称（禁止允许匿名访问）</summary>
    public string Bucket { get; set; } = "";

    /// <summary>地域</summary>
    public string Region { get; set; } = "us-east-1";

    /// <summary>访问密钥 ID（须由密钥管理注入，禁硬编码）</summary>
    public string AccessKeyId { get; set; } = "";

    /// <summary>访问密钥 Secret（须由密钥管理注入，禁硬编码）</summary>
    public string SecretAccessKey { get; set; } = "";

    /// <summary>路径风格访问（对接 MinIO 时须开启）</summary>
    public bool ForcePathStyle { get; set; }

    /// <summary>分段上传单片大小，低于此值改用单次上传</summary>
    public int PartSizeBytes { get; set; } = 8 * 1024 * 1024;
}
