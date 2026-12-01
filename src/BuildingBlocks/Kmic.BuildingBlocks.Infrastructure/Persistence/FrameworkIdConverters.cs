using Kmic.BuildingBlocks.Domain.Identifiers;
using Vogen;

namespace Kmic.BuildingBlocks.Infrastructure.Persistence;

// 框架强类型 ID 转换器在此集中声明，由 ModuleDbContext 统一注册
[EfCoreConverter<UserId>]
[EfCoreConverter<RoleId>]
[EfCoreConverter<SessionId>]
[EfCoreConverter<OrgUnitId>]
[EfCoreConverter<StoredFileId>]
internal sealed partial class FrameworkIdConverters;
