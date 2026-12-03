using System.Text.RegularExpressions;
using Kmic.BuildingBlocks.Domain.Results;
using Kmic.Identity.Domain.Errors;

namespace Kmic.Identity.Domain.Users;

/// <summary>手机号规范化，大陆号码统一加 +86，其余按国际格式校验</summary>
public static partial class MobileNumbers
{
    /// <summary>校验并规范化手机号，大陆号码兼容 86、0086 与 +86 前缀</summary>
    public static Result<string> Normalize(string? input)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return IdentityErrors.MobileInvalid;
        }

        var compact = Separators().Replace(input, string.Empty);
        if (compact.StartsWith("00", StringComparison.Ordinal))
        {
            compact = "+" + compact[2..];
        }

        if (MainlandWithoutPrefix().IsMatch(compact))
        {
            return "+86" + compact;
        }

        if (MainlandWithPrefix().IsMatch(compact))
        {
            return "+86" + compact[^11..];
        }

        // 其余国际号码须自带区号，且排除未通过大陆 11 位校验的 +86 号码
        return International().IsMatch(compact) && !compact.StartsWith("+86", StringComparison.Ordinal) ? compact : IdentityErrors.MobileInvalid;
    }

    [GeneratedRegex(@"[\s\-()]", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 100)]
    private static partial Regex Separators();

    [GeneratedRegex(@"^1[3-9]\d{9}$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 100)]
    private static partial Regex MainlandWithoutPrefix();

    [GeneratedRegex(@"^(?:\+86|86)1[3-9]\d{9}$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 100)]
    private static partial Regex MainlandWithPrefix();

    [GeneratedRegex(@"^\+[1-9]\d{6,14}$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 100)]
    private static partial Regex International();
}
