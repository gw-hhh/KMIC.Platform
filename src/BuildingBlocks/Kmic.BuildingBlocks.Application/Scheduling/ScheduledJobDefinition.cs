using Kmic.BuildingBlocks.Application.Messaging;

namespace Kmic.BuildingBlocks.Application.Scheduling;

/// <summary>已校验的定时任务定义</summary>
/// <param name="Cron">代码声明的默认 Cron 表达式</param>
public sealed record ScheduledJobDefinition(
    string Name,
    string Module,
    Type CommandType,
    string Cron,
    Func<ScheduledRun, ICommand<ScheduledJobOutcome>> Create,
    Misfire Misfire,
    string DisplayName);
