using Microsoft.EntityFrameworkCore;

namespace Kmic.BuildingBlocks.Infrastructure.Persistence;

/// <summary>模块只读查询上下文基类</summary>
/// <remarks>默认禁用变更跟踪与保存操作，且不可见当前命令未提交的修改，命令处理器禁止注入。</remarks>
public abstract class ModuleQueryDbContext : ModuleDbContext
{
    protected ModuleQueryDbContext(DbContextOptions options, ModuleDbContextServices services)
        : base(options, services) =>
        base.ChangeTracker.QueryTrackingBehavior = QueryTrackingBehavior.NoTracking;

    /// <summary>禁用保存操作</summary>
    public sealed override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default) =>
        throw new InvalidOperationException("查询上下文不能保存。");
}
