using System.Globalization;

namespace Kmic.BuildingBlocks.Presentation.Limits;

internal static class RetryAfter
{
    // 无精确等待时间时返回短固定退避秒数，防立即重试打垮依赖
    public const int DefaultSeconds = 5;

    public static void Set(HttpResponse response, int seconds = DefaultSeconds) =>
        response.Headers.RetryAfter = seconds.ToString(CultureInfo.InvariantCulture);
}
