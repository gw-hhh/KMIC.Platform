namespace Kmic.BuildingBlocks.Infrastructure.Cleanup;

/// <summary>框架清理任务配置</summary>
public sealed class PurgeOptions
{
    public const string Section = "Kmic:Purge";

    /// <summary>单批删除行数（每批独立提交）</summary>
    public int BatchSize { get; set; } = 5000;

    /// <summary>已投递 Outbox 与已处理 Inbox 的补投保留窗口</summary>
    public TimeSpan RedeliveryWindow { get; set; } = TimeSpan.FromDays(7);

    /// <summary>定时任务执行记录保留时长</summary>
    public TimeSpan ScheduledRunRetention { get; set; } = TimeSpan.FromDays(30);

    /// <summary>定时任务运行超时判定为中断的时长</summary>
    public TimeSpan AbandonRunningAfter { get; set; } = TimeSpan.FromHours(24);
}
