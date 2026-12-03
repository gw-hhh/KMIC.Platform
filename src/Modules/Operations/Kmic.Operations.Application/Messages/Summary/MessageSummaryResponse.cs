namespace Kmic.Operations.Application.Messages.Summary;

/// <summary>消息积压汇总</summary>
public sealed record MessageSummaryResponse(IReadOnlyList<ModuleBacklogItem> Modules);
