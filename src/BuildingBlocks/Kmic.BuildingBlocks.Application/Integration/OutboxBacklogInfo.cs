namespace Kmic.BuildingBlocks.Application.Integration;

/// <summary>发件箱积压概况</summary>
/// <param name="OldestAge">最早待投递消息的滞留时长</param>
public sealed record OutboxBacklogInfo(long Pending, TimeSpan OldestAge, long Dead);
