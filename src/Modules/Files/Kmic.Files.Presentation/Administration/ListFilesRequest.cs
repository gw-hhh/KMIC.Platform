using Kmic.BuildingBlocks.Domain.Identifiers;

namespace Kmic.Files.Presentation.Administration;

/// <param name="UploadedBy">上传人或生成请求人 ID</param>
/// <param name="From">登记时间起（含）</param>
/// <param name="To">登记时间止（不含）</param>
public sealed record ListFilesRequest(
    string? Q,
    string[]? Status,
    string? Profile,
    UserId? UploadedBy,
    DateTimeOffset? From,
    DateTimeOffset? To,
    string? OwnerModule,
    string? OwnerType,
    Guid? OwnerId,
    int Page = 1,
    int PageSize = 20,
    string? Sort = null);
