using System.Globalization;
using Kmic.BuildingBlocks.Application.Authorization;
using Kmic.BuildingBlocks.Application.Messaging;
using Kmic.BuildingBlocks.Application.Security;
using Kmic.BuildingBlocks.Domain.Results;
using Kmic.Identity.Domain.Roles;

namespace Kmic.Identity.Application.Catalog;

public sealed class SyncPermissionCatalogCommandHandler(
    PermissionCatalog permissions,
    DataScopeObjectCatalog scopeObjects,
    IPermissionCatalogStore store,
    IRoleRepository roles,
    ISecurityEventWriter securityEvents,
    TimeProvider time) : ICommandHandler<SyncPermissionCatalogCommand, CatalogSyncResult>
{
    public async ValueTask<Result<CatalogSyncResult>> Handle(SyncPermissionCatalogCommand command, CancellationToken cancellationToken)
    {
        var content = CatalogContent.From(permissions, scopeObjects);
        var hash = content.Hash();
        // 加事务级咨询锁后再比对哈希，避免多实例并发启动重复同步
        await store.LockSyncAsync(cancellationToken);
        if (string.Equals(await store.GetHashAsync(cancellationToken), hash, StringComparison.Ordinal))
        {
            return new CatalogSyncResult(false, null);
        }

        var now = time.GetUtcNow();
        var changes = await store.ApplyAsync(content, now, cancellationToken);
        await RenameOnRolesAsync(changes.Renames, cancellationToken);

        // 授予全部权限的角色不显式存明细，须同步目录哈希以推动授权缓存刷新
        foreach (var role in await roles.ListGrantingAllAsync(cancellationToken))
        {
            role.SyncCatalog(hash);
        }

        await store.SaveHashAsync(hash, now, cancellationToken);
        securityEvents.Write(new SecurityEvent("PermissionCatalogSynced", SecuritySeverity.Info, null)
        {
            Details = new Dictionary<string, string>(StringComparer.Ordinal)
            {
                ["permissionsAdded"] = Count(changes.PermissionsAdded),
                ["permissionsUpdated"] = Count(changes.PermissionsUpdated),
                ["permissionsRetired"] = Count(changes.PermissionsRetired),
                ["scopeObjectsAdded"] = Count(changes.ScopeObjectsAdded),
                ["scopeObjectsRetired"] = Count(changes.ScopeObjectsRetired),
            },
        });
        return new CatalogSyncResult(true, changes);
    }

    private static string Count(int value) => value.ToString(CultureInfo.InvariantCulture);

    // 权限改名时替换角色中的旧编码，并递增授权版本
    private async Task RenameOnRolesAsync(IReadOnlyDictionary<string, string> renames, CancellationToken ct)
    {
        if (renames.Count == 0)
        {
            return;
        }

        foreach (var role in await roles.ListWithPermissionsAsync([.. renames.Keys], ct))
        {
            role.RenamePermissions(renames);
        }
    }
}
