namespace Kmic.Configuration.Application.Preferences.Layers;

/// <summary>偏好管理清单，普通偏好排在前、偏好族排在后</summary>
public sealed record PreferenceDefinitionsResponse(IReadOnlyList<PreferenceDefinitionItem> Preferences);
