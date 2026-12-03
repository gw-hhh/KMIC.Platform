using Kmic.BuildingBlocks.Domain.Identifiers;

namespace Kmic.Identity.Presentation.Users;

/// <param name="SessionId">为空时强制下线全部会话</param>
public sealed record ForceLogoutRequest(SessionId? SessionId);
