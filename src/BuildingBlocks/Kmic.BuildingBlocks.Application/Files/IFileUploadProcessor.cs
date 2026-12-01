namespace Kmic.BuildingBlocks.Application.Files;

/// <summary>上传文件流处理器</summary>
/// <remarks>不持有数据库事务，须在写入前后以短事务维护文件元数据与状态</remarks>
public interface IFileUploadProcessor
{
    /// <summary>校验并写入上传文件流</summary>
    Task<UploadResult> StoreAsync(UploadProfile profile, string fileName, Stream content, string key, CancellationToken ct);
}
