namespace Kmic.BuildingBlocks.Infrastructure.Files;

/// <summary>S3 兼容存储连接配置</summary>
public sealed class S3FileStorageOptions
{
    /// <summary>S3 服务端点地址，生产环境填阿里云 OSS 内网地址，开发与测试环境填 MinIO 地址</summary>
    public string ServiceUrl { get; set; } = "";

    /// <summary>私有存储桶名称，禁止配置为允许匿名访问</summary>
    public string Bucket { get; set; } = "";

    /// <summary>地域</summary>
    public string Region { get; set; } = "us-east-1";

    /// <summary>访问密钥 ID，须由密钥管理注入，禁止硬编码到配置文件</summary>
    public string AccessKeyId { get; set; } = "";

    /// <summary>访问密钥 Secret，须由密钥管理注入，禁止硬编码到配置文件</summary>
    public string SecretAccessKey { get; set; } = "";

    /// <summary>是否启用地址拼桶名的路径风格访问，对接 MinIO 时须开启</summary>
    public bool ForcePathStyle { get; set; }

    /// <summary>分段上传的单片字节数，内容低于此阈值时改用单次上传</summary>
    public int PartSizeBytes { get; set; } = 8 * 1024 * 1024;
}
