namespace Kmic.Configuration.Application.Dictionaries.Sync;

/// <summary>字典类型同步结果</summary>
/// <param name="Updated">含显示名、层级或状态变更的数量</param>
public sealed record DictionarySyncResult(int Registered, int Updated, int Retired);
