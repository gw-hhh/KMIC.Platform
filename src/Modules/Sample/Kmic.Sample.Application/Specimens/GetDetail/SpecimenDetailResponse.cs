using Kmic.Sample.Application.Specimens.Shared;
using Kmic.Sample.Domain.Specimens;

namespace Kmic.Sample.Application.Specimens.GetDetail;

/// <summary>示例详情</summary>
public sealed record SpecimenDetailResponse(
    SpecimenId Id,
    long Version,
    string Number,
    string Title,
    SpecimenStatus Status,
    IReadOnlyList<SpecimenItemResponse> Items,
    IReadOnlyList<SpecimenAttachmentResponse> Attachments,
    IReadOnlyList<string> AllowedActions);
