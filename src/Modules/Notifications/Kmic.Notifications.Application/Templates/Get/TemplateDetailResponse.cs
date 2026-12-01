using System.Text.Json;
using System.Text.Json.Serialization;

namespace Kmic.Notifications.Application.Templates.Get;

/// <summary>通知模板详情</summary>
/// <param name="CarriesSecret">是否含一次性短时凭据</param>
/// <param name="Status">Active、Retired</param>
/// <param name="Example">预览默认示例数据，声明已移除时为空</param>
public sealed record TemplateDetailResponse(
    string Key,
    string DisplayName,
    string Module,
    string SenderProfile,
    bool CarriesSecret,
    string Status,
    [property: JsonPropertyName("version")] long ConcurrencyVersion,
    IReadOnlyList<TemplateChannelInfo> Channels,
    IReadOnlyList<string> Variables,
    JsonElement? Example,
    IReadOnlyList<TemplateVersionInfo> Versions);
