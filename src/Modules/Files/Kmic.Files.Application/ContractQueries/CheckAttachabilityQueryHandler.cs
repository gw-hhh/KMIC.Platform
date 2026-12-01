using Kmic.BuildingBlocks.Application.Messaging;
using Kmic.BuildingBlocks.Domain.Identifiers;
using Kmic.BuildingBlocks.Domain.Results;
using Kmic.Files.Contracts;
using Kmic.Files.Domain.Files;
using Microsoft.EntityFrameworkCore;

namespace Kmic.Files.Application.ContractQueries;

public sealed class CheckAttachabilityQueryHandler(IFilesQueryDb db) : IQueryHandler<CheckAttachabilityQuery, IReadOnlyList<FileSnapshot>>
{
    public async ValueTask<Result<IReadOnlyList<FileSnapshot>>> Handle(CheckAttachabilityQuery query, CancellationToken cancellationToken)
    {
        var ids = query.FileIds.Select(StoredFileId.From).ToList();
        var uploader = UserId.From(query.UploaderId);
        var bySystem = uploader == UserId.System;
        // Detached 保留期内允许重新关联；Available 须由原上传人关联，系统身份可关联无上传人的生成文件
        var rows = await db.Files
            .Where(f => ids.Contains(f.Id)
                && (f.Status == StoredFileStatus.Detached
                    || (f.Status == StoredFileStatus.Available && (f.UploadedBy == uploader || (bySystem && f.UploadedBy == null)))))
            .Select(f => new { f.Id, f.OriginalName, f.Size, f.FileType })
            .ToListAsync(cancellationToken);
        var snapshots = rows
            .Where(r => r.Size is not null && r.FileType is not null)
            .Select(r => new FileSnapshot(r.Id.Value, r.OriginalName, r.Size!.Value, r.FileType!))
            .ToList();
        return snapshots;
    }
}
