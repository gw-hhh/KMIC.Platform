using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Kmic.BuildingBlocks.Hosting.Health;

// 仅限内网直连访问的依赖状态端点
internal static class DependencyEndpoint
{
    public const string Path = "/health/dependencies";

    public static IEndpointConventionBuilder Map(IEndpointRouteBuilder app)
    {
        ArgumentNullException.ThrowIfNull(app);

        return app.MapGet(Path, async (HttpContext http, HealthCheckService health, CancellationToken ct) =>
        {
            // 公网或经反向代理转发的请求一律返回 404，避免暴露内部基础设施状态
            if (!InternalRequests.IsInternal(http))
            {
                return Results.NotFound();
            }

            var report = await health.CheckHealthAsync(registration => registration.Tags.Contains(DependencyHealth.Tag), ct);
            return Results.Json(Describe(report), statusCode: report.Status == HealthStatus.Unhealthy ? StatusCodes.Status503ServiceUnavailable : StatusCodes.Status200OK);
        }).ExcludeFromDescription();
    }

    private static DependencyReport Describe(HealthReport report) => new(
        report.Status.ToString(),
        report.TotalDuration.TotalMilliseconds,
        [.. report.Entries
            .OrderBy(e => e.Key, StringComparer.Ordinal)
            .Select(e => new DependencyEntry(e.Key, e.Value.Status.ToString(), Explain(e.Value), e.Value.Duration.TotalMilliseconds))]);

    private static string Explain(HealthReportEntry entry) => entry.Exception switch
    {
        null => entry.Description ?? "",
        OperationCanceledException or TimeoutException => "超时",
        _ => "检查失败",
    };
}
