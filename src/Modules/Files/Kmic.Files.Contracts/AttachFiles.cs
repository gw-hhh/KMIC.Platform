using Kmic.BuildingBlocks.Contracts.Messaging;

namespace Kmic.Files.Contracts;

/// <summary>登记业务对象对文件的引用，仅限经 IFileAttachments 发送</summary>
/// <param name="FileIds">文件 ID</param>
/// <param name="OwnerModule">引用文件的业务模块</param>
/// <param name="OwnerType">业务对象类型</param>
/// <param name="OwnerId">业务对象 ID</param>
[IntegrationMessage(AttachFiles.MessageName)]
[MessageSubjects(nameof(FileIds))]
public sealed record AttachFiles(IReadOnlyList<Guid> FileIds, string OwnerModule, string OwnerType, Guid OwnerId) : IIntegrationRequest
{
    /// <summary>消息类型名，用于探查未完成的文件关联请求</summary>
    public const string MessageName = "Files.AttachFiles";
}
