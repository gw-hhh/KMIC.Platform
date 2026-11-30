namespace Kmic.BuildingBlocks.Application.Integration;

/// <summary>消息补投结果</summary>
/// <param name="Candidates">指定区间内符合条件的消息数</param>
public sealed record RedeliverResult(RouteAdminOutcome Outcome, long Candidates, long Written);
