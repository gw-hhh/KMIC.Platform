using Kmic.BuildingBlocks.Application.Messaging;
using Kmic.BuildingBlocks.Application.UseCases;

namespace Kmic.Files.Application.Uploads.Reject;

/// <summary>登记上传失败原因并将文件标记为被拒绝；仅限原上传人调用</summary>
/// <param name="FileId">文件 ID</param>
/// <param name="Reason">原因</param>
[AllowAuthenticated]
[NotAudited("上传状态变化记入文件历史")]
[NotIdempotent("拒绝后重复提交会因状态不符而失败")]
public sealed record RejectUploadCommand(Guid FileId, string Reason) : ICommand;
