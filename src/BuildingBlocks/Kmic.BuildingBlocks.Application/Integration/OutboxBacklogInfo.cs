namespace Kmic.BuildingBlocks.Application.Integration;

/// <summary>发件箱积压概况</summary>
/// <param name="OldestAge">最早滞留时长，自待投递消息写入发件箱起算</param>
public sealed record OutboxBacklogInfo(long Pending, TimeSpan OldestAge, long Dead);
