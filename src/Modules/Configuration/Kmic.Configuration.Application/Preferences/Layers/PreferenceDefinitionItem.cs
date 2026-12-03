using System.Text.Json;
using Kmic.Configuration.Domain.Preferences;

namespace Kmic.Configuration.Application.Preferences.Layers;

/// <summary>偏好管理列表项</summary>
public sealed record PreferenceDefinitionItem(
    string Key,
    string DisplayName,
    string? Module,
    bool IsFamily,
    IReadOnlyList<PreferenceLayer> Layers,
    JsonElement? DefaultValue,
    PreferenceLayerValue? SystemLayer,
    IReadOnlyList<PreferenceLayerValue> RoleLayers);
