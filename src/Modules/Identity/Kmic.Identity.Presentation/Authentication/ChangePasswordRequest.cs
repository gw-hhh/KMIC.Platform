namespace Kmic.Identity.Presentation.Authentication;

public sealed record ChangePasswordRequest(string? OldPassword, string NewPassword)
{
    // 禁用编译器生成的实现，避免输出密码或令牌明文
    public override string ToString() => nameof(ChangePasswordRequest);
}
