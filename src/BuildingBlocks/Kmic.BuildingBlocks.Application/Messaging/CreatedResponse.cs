using System.Text.Json.Serialization;
using Kmic.BuildingBlocks.Domain.Identifiers;

namespace Kmic.BuildingBlocks.Application.Messaging;

/// <summary>创建返回值，子实体须传 <paramref name="OwnerId" /> 以回填聚合根版本号</summary>
public sealed record CreatedResponse<TId>(TId Id, [property: JsonPropertyName("version")] long ConcurrencyVersion = 0, [property: JsonIgnore] Guid? OwnerId = null) : IHasConcurrencyVersion
    where TId : struct, IStronglyTypedId
{
    [JsonIgnore]
    public Guid AggregateId => OwnerId ?? Id.Value;

    public IHasConcurrencyVersion WithConcurrencyVersion(long version) => this with { ConcurrencyVersion = version };
}
