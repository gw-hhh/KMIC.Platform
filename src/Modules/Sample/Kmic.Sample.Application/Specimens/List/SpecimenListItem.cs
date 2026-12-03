using Kmic.Sample.Domain.Specimens;

namespace Kmic.Sample.Application.Specimens.List;

/// <summary>示例列表项</summary>
public sealed record SpecimenListItem(SpecimenId Id, string Number, string Title, SpecimenStatus Status, DateTimeOffset CreatedAt);
