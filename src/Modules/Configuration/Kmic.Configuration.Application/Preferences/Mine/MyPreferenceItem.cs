using System.Text.Json;

namespace Kmic.Configuration.Application.Preferences.Mine;

/// <summary>个人偏好项</summary>
/// <param name="Value">当前生效值</param>
/// <param name="Source">生效值来源</param>
/// <param name="CanSet">能否修改个人层</param>
public sealed record MyPreferenceItem(string Key, string DisplayName, bool IsFamily, JsonElement Value, PreferenceSource Source, bool CanSet);
