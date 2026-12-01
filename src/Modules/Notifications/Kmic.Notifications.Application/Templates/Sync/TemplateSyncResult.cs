namespace Kmic.Notifications.Application.Templates.Sync;

/// <summary>模板同步结果</summary>
/// <param name="Updated">更新或恢复声明的数量</param>
public sealed record TemplateSyncResult(int Added, int Updated, int Retired);
