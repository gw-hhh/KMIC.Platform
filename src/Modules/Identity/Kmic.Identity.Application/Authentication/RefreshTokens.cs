using System.Buffers.Text;
using System.Security.Cryptography;
using System.Text;

namespace Kmic.Identity.Application.Authentication;

public static class RefreshTokens
{
    private const int TokenBytes = 32;

    /// <summary>生成 Base64Url 编码的 32 字节随机刷新令牌</summary>
    public static string Generate() => Base64Url.EncodeToString(RandomNumberGenerator.GetBytes(TokenBytes));

    /// <summary>计算令牌的小写十六进制 SHA-256 哈希，持久化层仅保存哈希值</summary>
    public static string Hash(string token)
    {
        ArgumentNullException.ThrowIfNull(token);
        return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
    }
}
