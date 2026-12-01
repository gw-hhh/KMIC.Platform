namespace Kmic.Configuration.Presentation.Settings;

public sealed record ListSettingChangesRequest(string? Key, DateTimeOffset? From, DateTimeOffset? To, int Page = 1, int PageSize = 20, string? Sort = null);
