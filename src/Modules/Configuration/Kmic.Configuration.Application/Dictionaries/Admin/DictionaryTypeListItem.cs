using System.Text.Json.Serialization;
using Kmic.Configuration.Domain.Dictionaries;

namespace Kmic.Configuration.Application.Dictionaries.Admin;

/// <summary>字典类型列表项</summary>
public sealed record DictionaryTypeListItem(
    string Code,
    string DisplayName,
    string OwnerModule,
    bool IsHierarchical,
    DictionaryTypeStatus Status,
    int ItemCount,
    int ActiveItemCount,
    [property: JsonPropertyName("version")] long ConcurrencyVersion);
