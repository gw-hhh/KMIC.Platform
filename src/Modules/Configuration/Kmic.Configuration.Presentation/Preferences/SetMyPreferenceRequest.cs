using System.Text.Json;

namespace Kmic.Configuration.Presentation.Preferences;

public sealed record SetMyPreferenceRequest(JsonElement Value);
