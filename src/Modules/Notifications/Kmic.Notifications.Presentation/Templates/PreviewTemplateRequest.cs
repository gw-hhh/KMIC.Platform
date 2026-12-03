using System.Text.Json;
using Kmic.Notifications.Domain.Templates;

namespace Kmic.Notifications.Presentation.Templates;

/// <param name="Channel">Email、Sms 或 InApp</param>
public sealed record PreviewTemplateRequest(TemplateChannel Channel, string Subject, string Body, JsonElement? Model = null);
