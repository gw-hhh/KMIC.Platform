using System.Security.Cryptography;
using System.Text;

namespace Kmic.Identity.Application.Authentication;

public static class LoginNames
{
    /// <summary>生成登录失败计数键：去空白转小写后取小写 SHA-256</summary>
    public static string Hash(string account)
    {
        ArgumentNullException.ThrowIfNull(account);
        return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(account.Trim().ToLowerInvariant())));
    }
}
