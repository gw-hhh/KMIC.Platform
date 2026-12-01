namespace Kmic.BuildingBlocks.Presentation.Http;

/// <summary>不经 Result、由框架直接返回的 HTTP 错误定义</summary>
public sealed record FrameworkProblem(string Code, int Status, string Title, bool Retryable = false);
