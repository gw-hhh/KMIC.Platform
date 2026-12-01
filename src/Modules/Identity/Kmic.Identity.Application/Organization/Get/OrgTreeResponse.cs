using System.Text.Json.Serialization;

namespace Kmic.Identity.Application.Organization.Get;

/// <summary>组织树（含全部组织单元平铺列表）</summary>
public sealed record OrgTreeResponse([property: JsonPropertyName("version")] long ConcurrencyVersion, IReadOnlyList<OrgUnitItem> Units);
