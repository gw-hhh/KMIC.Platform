using System.Text.Json;

namespace Kmic.Configuration.Presentation.Settings;

/// <param name="ExpectedVersion">首次设置时为空</param>
public sealed record SetSettingRequest(JsonElement Value, string Reason, long? ExpectedVersion);
