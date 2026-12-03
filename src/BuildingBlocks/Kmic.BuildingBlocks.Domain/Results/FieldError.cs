namespace Kmic.BuildingBlocks.Domain.Results;

/// <summary>字段级校验错误</summary>
public sealed record FieldError(string Path, string Code, string Message);
