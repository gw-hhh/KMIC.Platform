using Kmic.BuildingBlocks.Domain.Identifiers;

namespace Kmic.Identity.Application.Users.ResetPassword;

/// <summary>重置密码的结果</summary>
/// <param name="Id">用户 ID</param>
/// <param name="TemporaryPassword">临时密码</param>
public sealed record ResetUserPasswordResponse(UserId Id, string TemporaryPassword)
{
    // 禁用编译器生成的 ToString 实现，避免在日志中输出临时密码明文
    public override string ToString() => $"{nameof(ResetUserPasswordResponse)} {{ Id = {Id} }}";
}
