using Kmic.BuildingBlocks.Domain.Identifiers;

namespace Kmic.Identity.Presentation.Authorization;

/// <param name="ScopeObject">范围对象编码，不传时不返回数据范围</param>
public sealed record ExplainAuthorizationRequest(UserId UserId, RoleId RoleId, string? ScopeObject);
