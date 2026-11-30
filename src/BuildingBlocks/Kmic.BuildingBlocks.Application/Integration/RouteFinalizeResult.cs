namespace Kmic.BuildingBlocks.Application.Integration;

/// <summary>终结订阅的结果</summary>
/// <param name="Unfinished">尚未处理完成的消息条数</param>
public sealed record RouteFinalizeResult(RouteAdminOutcome Outcome, long Unfinished);
