namespace Kmic.Notifications.Application.Templates.Preview;

/// <summary>模板预览结果；成功时返回主题与正文，失败时返回原因</summary>
public sealed record TemplatePreviewResponse(string? Subject, string? Body, string? Error);
