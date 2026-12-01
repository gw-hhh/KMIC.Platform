namespace Kmic.Notifications.Application.Templates.List;

/// <summary>通知模板列表项</summary>
/// <param name="CarriesSecret">是否含一次性短时凭据</param>
/// <param name="Status">Active、Retired</param>
/// <param name="ActiveVersions">各渠道选用的发布版本号</param>
public sealed record TemplateListItem(
    string Key,
    string DisplayName,
    string Module,
    IReadOnlyList<string> Channels,
    bool CarriesSecret,
    string Status,
    IReadOnlyDictionary<string, int> ActiveVersions,
    DateTimeOffset? LastPublishedAt);
