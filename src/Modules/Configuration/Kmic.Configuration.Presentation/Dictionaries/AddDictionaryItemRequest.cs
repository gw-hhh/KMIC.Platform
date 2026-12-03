namespace Kmic.Configuration.Presentation.Dictionaries;

/// <param name="ExpectedVersion">字典类型的预期版本号</param>
public sealed record AddDictionaryItemRequest(long ExpectedVersion, string Code, string Name, string? ParentCode, int? SortOrder);
