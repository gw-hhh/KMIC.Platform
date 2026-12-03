using Kmic.Notifications.Domain.Templates;

namespace Kmic.Notifications.Presentation.Templates;

/// <param name="Channel">Email、Sms 或 InApp</param>
public sealed record RevertTemplateRequest(TemplateChannel Channel, long? ExpectedVersion = null);
