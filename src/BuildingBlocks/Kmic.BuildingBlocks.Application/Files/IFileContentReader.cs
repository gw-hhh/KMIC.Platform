namespace Kmic.BuildingBlocks.Application.Files;

/// <summary>文件内容读取器</summary>
/// <remarks>不校验访问权限，存储键须来自已授权的下载查询</remarks>
public interface IFileContentReader
{
    /// <summary>打开文件读取流（由调用方释放），不存在时抛 <see cref="FileNotFoundException" /></summary>
    Task<Stream> OpenReadAsync(string storageKey, CancellationToken ct);
}
