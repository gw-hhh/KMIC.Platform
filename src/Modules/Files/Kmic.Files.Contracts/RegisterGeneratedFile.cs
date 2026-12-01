using Kmic.BuildingBlocks.Contracts.Messaging;

namespace Kmic.Files.Contracts;

/// <summary>登记业务模块生成的文件</summary>
/// <param name="ObjectVersionId">对象版本 ID，未开启版本控制时为空</param>
/// <param name="RequestedBy">请求人 ID，无发起用户时为空</param>
/// <param name="ExpiresAt">未关联时的清理到期时间</param>
[IntegrationMessage(RegisterGeneratedFile.MessageName)]
[MessageSubjects(nameof(FileId))]
public sealed record RegisterGeneratedFile(
    Guid FileId,
    string StorageKey,
    string? ObjectVersionId,
    string OriginalName,
    string FileType,
    string ContentType,
    long Size,
    string Sha256,
    string Source,
    Guid? RequestedBy,
    DateTimeOffset ExpiresAt) : IIntegrationRequest
{
    /// <summary>消息类型名，供对账任务在删除未登记对象前探查未完成的登记请求</summary>
    public const string MessageName = "Files.RegisterGeneratedFile";
}
