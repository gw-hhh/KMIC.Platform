namespace Kmic.BuildingBlocks.Application.Integration;

/// <summary>终结订阅的结果</summary>
public sealed record RouteFinalizeResult(RouteAdminOutcome Outcome, long Unfinished);
