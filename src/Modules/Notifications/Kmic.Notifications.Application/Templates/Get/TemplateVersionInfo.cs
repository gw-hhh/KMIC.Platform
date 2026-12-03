namespace Kmic.Notifications.Application.Templates.Get;

/// <summary>模板发布版本</summary>
public sealed record TemplateVersionInfo(int Version, string Channel, string Subject, string Body, Guid PublishedBy, DateTimeOffset PublishedAt, string? Remark);
