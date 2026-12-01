using Kmic.BuildingBlocks.Application.Access;
using Kmic.BuildingBlocks.Application.Execution;
using Kmic.BuildingBlocks.Application.Messaging;
using Kmic.BuildingBlocks.Application.Security;
using Kmic.BuildingBlocks.Domain.Results;
using Kmic.Identity.Application.Authorization;
using Kmic.Identity.Domain.Organization;

namespace Kmic.Identity.Application.Organization.Move;

public sealed class MoveOrgUnitCommandHandler(IOrgTreeRepository trees, ISecurityEventWriter securityEvents, IOperatorRecheck recheck, IExecutionContext execution)
    : AuthorizationAdminCommandHandler<MoveOrgUnitCommand, VersionedResponse<OrgTreeId>>(recheck, execution)
{
    protected override async ValueTask<Result<VersionedResponse<OrgTreeId>>> ExecuteAsync(MoveOrgUnitCommand command, IAccessContext access, CancellationToken cancellationToken)
    {
        var loaded = await trees.GetForUpdateAsync(OrgTreeId.Default, command.ExpectedVersion, cancellationToken);
        if (loaded.IsFailure)
        {
            return loaded.Error;
        }

        // 子树移动、防成环及路径重算均在 OrgTree 聚合内完成，由整树版本号保证并发一致
        return AuthorizationChangeEvents.Complete(securityEvents, loaded.Value.Move(command.Id, command.NewParentId), "OrgTree", loaded.Value.Id, "OrgUnitMoved");
    }
}
