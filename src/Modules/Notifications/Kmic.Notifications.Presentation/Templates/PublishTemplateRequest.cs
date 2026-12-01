using Kmic.Notifications.Domain.Templates;

namespace Kmic.Notifications.Presentation.Templates;

/// <param name="Channel">Email、Sms 或 InApp</param>
public sealed record PublishTemplateRequest(TemplateChannel Channel, string Subject, string Body, string? Remark = null, long? ExpectedVersion = null);
