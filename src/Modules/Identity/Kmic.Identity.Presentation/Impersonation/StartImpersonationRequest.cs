using Kmic.BuildingBlocks.Domain.Identifiers;

namespace Kmic.Identity.Presentation.Impersonation;

public sealed record StartImpersonationRequest(RoleId? RoleId, string Reason);
