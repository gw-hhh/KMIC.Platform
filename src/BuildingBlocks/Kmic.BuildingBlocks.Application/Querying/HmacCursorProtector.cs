using System.Buffers.Text;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;

namespace Kmic.BuildingBlocks.Application.Querying;

/// <summary><see cref="ICursorProtector" /> 的默认实现，采用 Base64Url 编码载荷并附带 HMAC-SHA256 签名</summary>
public sealed class HmacCursorProtector : ICursorProtector
{
    private const char Separator = '.';
    private const int MinKeyBytes = 32;

    private readonly byte[] _key;

    /// <summary>初始化游标签名器</summary>
    /// <remarks>优先使用配置中的签名密钥；未配置时自动生成进程内随机密钥，仅适用于单实例开发或测试环境。</remarks>
    public HmacCursorProtector(IOptions<CursorOptions> options)
    {
        ArgumentNullException.ThrowIfNull(options);

        _key = options.Value.SigningKey is { Length: > 0 } configured
            ? ReadKey(configured)
            : RandomNumberGenerator.GetBytes(MinKeyBytes);
    }

    public string Protect(string key, Guid id)
    {
        ArgumentNullException.ThrowIfNull(key);

        // 排序键在前、ID 在后，以换行符分隔（排序键仅限数值或 ISO 时间文本，不含换行符）
        var payload = Base64Url.EncodeToString(Encoding.UTF8.GetBytes(string.Create(CultureInfo.InvariantCulture, $"{key}\n{id:N}")));
        return payload + Separator + Base64Url.EncodeToString(Sign(payload));
    }

    public bool TryUnprotect(string cursor, out string key, out Guid id)
    {
        key = string.Empty;
        id = Guid.Empty;
        // 限制最大游标长度，拦截超长恶意输入消耗解码与 HMAC 计算资源
        if (string.IsNullOrEmpty(cursor) || cursor.Length > 512)
        {
            return false;
        }

        // 先使用定长比较验证 HMAC 签名，防止计时侧信道探测并确保未被篡改后再解码载荷
        var parts = cursor.Split(Separator);
        if (parts.Length != 2 || !TryDecode(parts[1], out var signature) || !CryptographicOperations.FixedTimeEquals(signature, Sign(parts[0])))
        {
            return false;
        }

        if (!TryDecode(parts[0], out var payload))
        {
            return false;
        }

        var text = Encoding.UTF8.GetString(payload);
        var newline = text.IndexOf('\n', StringComparison.Ordinal);
        if (newline <= 0 || !Guid.TryParseExact(text.AsSpan(newline + 1), "N", out id))
        {
            return false;
        }

        key = text[..newline];
        return true;
    }

    private static byte[] ReadKey(string configured)
    {
        try
        {
            var bytes = Convert.FromBase64String(configured);
            return bytes.Length >= MinKeyBytes
                ? bytes
                : throw new InvalidOperationException($"Kmic:Paging:SigningKey 解码后长度须至少 {MinKeyBytes} 字节。");
        }
        catch (FormatException exception)
        {
            throw new InvalidOperationException("Kmic:Paging:SigningKey 不是有效的 Base64 字符串。", exception);
        }
    }

    private static bool TryDecode(string text, out byte[] bytes)
    {
        try
        {
            bytes = Base64Url.DecodeFromChars(text);
            return true;
        }
        catch (FormatException)
        {
            bytes = [];
            return false;
        }
    }

    private byte[] Sign(string payload) => HMACSHA256.HashData(_key, Encoding.ASCII.GetBytes(payload));
}
