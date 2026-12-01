using Kmic.Identity.Domain.Roles;

namespace Kmic.Identity.Presentation.Roles;

public sealed record SetRoleDataScopesRequest(long ExpectedVersion, RoleScopeLevel DefaultLevel, IReadOnlyDictionary<string, RoleScopeLevel> Overrides);
