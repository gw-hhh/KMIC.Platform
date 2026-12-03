using System.Text.Json.Serialization;

namespace Kmic.Identity.Application.Authentication;

/// <summary>认证令牌响应；网页端刷新令牌经 Cookie 传递，响应体为空</summary>
/// <param name="TokenType">固定为 Bearer</param>
/// <param name="ExpiresIn">有效期，单位秒</param>
/// <param name="RefreshToken">刷新令牌，未签发时为空</param>
public sealed record AuthTokens(
    [property: JsonPropertyName("access_token")] string AccessToken,
    [property: JsonPropertyName("token_type")] string TokenType,
    [property: JsonPropertyName("expires_in")] int ExpiresIn,
    [property: JsonPropertyName("refresh_token")] string? RefreshToken,
    [property: JsonPropertyName("passwordChangeRequired")] bool PasswordChangeRequired)
{
    // 禁用编译器生成的 ToString 实现，避免在日志中输出令牌明文
    public override string ToString() => nameof(AuthTokens);
}
