using Kmic.Files.Domain.Files;
using Kmic.Files.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Kmic.Files.Infrastructure.Deletion;

// 文件删除队列存储；更新结果时须匹配本次领取令牌
internal sealed class FilesDeletionStore(FilesDbContext context)
{
    private static readonly string _deleting = StoredFileStatus.Deleting.Code;
    private static readonly string _purged = StoredFileStatus.Purged.Code;

    // 使用 FOR UPDATE SKIP LOCKED 避免多实例重复领取；覆盖 Deleting 与尚未删除对象的 Purged 记录，并排除已达重试上限的项
    public async Task<IReadOnlyList<DeletionItem>> ClaimAsync(int max, Guid token, TimeSpan lease, int maxAttempts, CancellationToken ct) =>
        await context.Database.SqlQuery<DeletionItem>(
            $"""
            UPDATE "Files"."StoredFile" AS f
            SET "LeaseToken" = {token}, "LeaseUntil" = clock_timestamp() + {lease}, "DeleteAttempts" = f."DeleteAttempts" + 1
            FROM (
                SELECT "Id" FROM "Files"."StoredFile"
                WHERE ("Status" = {_deleting} OR ("Status" = {_purged} AND "ObjectDeletedAt" IS NULL))
                  AND ("NextAttemptAt" IS NULL OR "NextAttemptAt" <= clock_timestamp())
                  AND ("LeaseUntil" IS NULL OR "LeaseUntil" < clock_timestamp())
                  AND "DeleteAttempts" < {maxAttempts}
                ORDER BY COALESCE("NextAttemptAt", "UploadedAt")
                LIMIT {max}
                FOR UPDATE SKIP LOCKED) AS c
            WHERE f."Id" = c."Id"
            RETURNING f."Id" AS "Id", f."StorageKey" AS "StorageKey", f."Status" AS "Status"
            """).ToListAsync(ct);

    // 对象删除后，删除中的文件连同引用记录一起移除；已彻底删除的文件保留记录并登记删除完成
    public async Task CompleteAsync(DeletionItem item, Guid token, CancellationToken ct)
    {
        if (string.Equals(item.Status, _deleting, StringComparison.Ordinal))
        {
            await context.Database.ExecuteSqlAsync(
                $"""DELETE FROM "Files"."StoredFile" WHERE "Id" = {item.Id} AND "LeaseToken" = {token} AND "Status" = {_deleting}""", ct);
            return;
        }

        await context.Database.ExecuteSqlAsync(
            $"""
            UPDATE "Files"."StoredFile"
            SET "ObjectDeletedAt" = clock_timestamp(), "LeaseToken" = NULL, "LeaseUntil" = NULL
            WHERE "Id" = {item.Id} AND "LeaseToken" = {token} AND "Status" = {_purged}
            """, ct);
    }

    // 删除失败：重新入队，按尝试次数退避（1、2、4……分钟，最长 1 小时）
    public async Task FailAsync(DeletionItem item, Guid token, CancellationToken ct) =>
        await context.Database.ExecuteSqlAsync(
            $"""
            UPDATE "Files"."StoredFile"
            SET "LeaseToken" = NULL, "LeaseUntil" = NULL,
                "NextAttemptAt" = clock_timestamp() + LEAST(power(2, "DeleteAttempts" - 1) * interval '1 minute', interval '1 hour')
            WHERE "Id" = {item.Id} AND "LeaseToken" = {token}
            """, ct);
}
