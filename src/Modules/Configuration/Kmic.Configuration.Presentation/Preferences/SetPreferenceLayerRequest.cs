using System.Text.Json;

namespace Kmic.Configuration.Presentation.Preferences;

/// <param name="ExpectedVersion">首次设置时为空</param>
public sealed record SetPreferenceLayerRequest(JsonElement Value, long? ExpectedVersion);
