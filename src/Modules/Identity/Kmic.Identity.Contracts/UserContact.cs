namespace Kmic.Identity.Contracts;

/// <param name="Email">邮箱，未填写时为空</param>
/// <param name="Mobile">手机号，未填写时为空</param>
public sealed record UserContact(Guid UserId, string DisplayName, string? Email, string? Mobile, bool IsActive);
