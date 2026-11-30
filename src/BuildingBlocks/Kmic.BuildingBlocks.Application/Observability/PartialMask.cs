namespace Kmic.BuildingBlocks.Application.Observability;

/// <summary>部分脱敏工具，保留首尾字符并用星号遮盖中间部分</summary>
public static class PartialMask
{
    /// <summary>保留前 3 位与后 4 位，其余字符用星号替换</summary>
    /// <remarks>例如 138****5678；当字符总长度不超过 7 位时，全量遮盖以免直接泄露原文。</remarks>
    public static string Middle(string value)
    {
        ArgumentNullException.ThrowIfNull(value);

        const int Head = 3;
        const int Tail = 4;
        // 长度不足以保留前后缀时全量打码，防止短号段或异常值通过前后缀反推
        return value.Length <= Head + Tail
            ? new string('*', value.Length)
            : value[..Head] + new string('*', value.Length - Head - Tail) + value[^Tail..];
    }

    /// <summary>保留邮箱首字符与域名，遮盖中间用户名</summary>
    /// <remarks>例如 z***@example.com；若不含合法的 @ 符号位置，则全量遮盖。</remarks>
    public static string Email(string value)
    {
        ArgumentNullException.ThrowIfNull(value);

        var at = value.IndexOf('@', StringComparison.Ordinal);
        return at <= 0 ? new string('*', value.Length) : value[0] + "***" + value[at..];
    }

    /// <summary>按内容特征自动选择遮盖方式</summary>
    /// <remarks>包含 @ 时按邮箱脱敏，其余情况按手机号或证件号规则遮盖中间部分。</remarks>
    public static string Of(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return value.Contains('@', StringComparison.Ordinal) ? Email(value) : Middle(value);
    }
}
