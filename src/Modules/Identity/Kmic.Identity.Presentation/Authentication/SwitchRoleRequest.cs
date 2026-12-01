using Kmic.BuildingBlocks.Domain.Identifiers;

namespace Kmic.Identity.Presentation.Authentication;

public sealed record SwitchRoleRequest(RoleId RoleId);
