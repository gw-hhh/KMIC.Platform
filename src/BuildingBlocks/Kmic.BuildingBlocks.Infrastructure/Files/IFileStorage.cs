namespace Kmic.BuildingBlocks.Infrastructure.Files;

/// <summary>文件对象存储抽象（仅供 Files 与框架内部使用）</summary>
public interface IFileStorage
{
    /// <summary>流式写入，大文件在内部自动分段上传</summary>
    Task<StoredObject> WriteAsync(string key, Stream content, string contentType, CancellationToken ct);

    /// <summary>打开读取流（不存在时抛 FileNotFoundException）</summary>
    Task<Stream> OpenReadAsync(string key, CancellationToken ct);

    /// <summary>删除对象（不存在则忽略；版本桶写入删除标记）</summary>
    Task DeleteAsync(string key, CancellationToken ct);

    /// <summary>判断对象是否存在</summary>
    Task<bool> ExistsAsync(string key, string? versionId, CancellationToken ct);

    /// <summary>生成带有效期的直链下载地址，仅 S3 存储支持</summary>
    Task<Uri> GetDownloadUrlAsync(string key, TimeSpan validFor, string downloadName, CancellationToken ct);

    /// <summary>按前缀列举全部存储键，供存储对账使用</summary>
    IAsyncEnumerable<string> ListAsync(string prefix, CancellationToken ct);
}
