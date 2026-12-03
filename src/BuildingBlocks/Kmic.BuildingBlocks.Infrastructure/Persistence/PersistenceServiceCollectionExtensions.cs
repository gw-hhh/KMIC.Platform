using Kmic.BuildingBlocks.Application;
using Kmic.BuildingBlocks.Application.Auditing;
using Kmic.BuildingBlocks.Application.Events;
using Kmic.BuildingBlocks.Application.Execution;
using Kmic.BuildingBlocks.Application.Exports;
using Kmic.BuildingBlocks.Application.Integration;
using Kmic.BuildingBlocks.Application.Jobs;
using Kmic.BuildingBlocks.Application.Locking;
using Kmic.BuildingBlocks.Application.Numbering;
using Kmic.BuildingBlocks.Application.ReadModels;
using Kmic.BuildingBlocks.Domain.Entities;
using Kmic.BuildingBlocks.Domain.Identifiers;
using Kmic.BuildingBlocks.Domain.Repositories;
using Kmic.BuildingBlocks.Domain.Results;
using Kmic.BuildingBlocks.Infrastructure.Auditing;
using Kmic.BuildingBlocks.Infrastructure.Caching;
using Kmic.BuildingBlocks.Infrastructure.History;
using Kmic.BuildingBlocks.Infrastructure.Jobs;
using Kmic.BuildingBlocks.Infrastructure.Messaging;
using Kmic.BuildingBlocks.Infrastructure.Numbering;
using Kmic.BuildingBlocks.Infrastructure.Observability;
using Kmic.BuildingBlocks.Infrastructure.Pipeline;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

namespace Kmic.BuildingBlocks.Infrastructure.Persistence;

public static class PersistenceServiceCollectionExtensions
{
    /// <summary>注册持久化、事务管道、消息队列与后台作业服务</summary>
    public static IServiceCollection AddKmicPersistence(this IServiceCollection services, Action<DatabaseOptions> configure)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configure);

        services.Configure(configure);
        services.AddOptions<IdempotencyOptions>();
        services.TryAddSingleton<DataSources>();
        services.TryAddScoped<SaveChangesGate>();
        services.TryAddScoped<ModuleDbContextServices>();
        services.AddKmicCache();
        services.AddKmicSlowQueryLog();
        services.AddModuleContextRegistries();
        services.AddOperationsAdminServices();
        services.TryAddScoped<CommandTransaction>();
        services.TryAddScoped<ITransactionLocks, TransactionLocks>();
        services.TryAddScoped<IUnfinishedMessageProbe, UnfinishedMessageProbe>();
        services.TryAddScoped<OutboxWriter>();
        services.TryAddSingleton<MessagingAdmission>();
        services.TryAddSingleton<ModuleFrameworkTables>();
        services.TryAddSingleton<OutboxDispatcher>();
        services.TryAddScoped<CurrentInboxMessage>();
        services.TryAddSingleton<InboxProcessor>();
        services.TryAddScoped(typeof(IReadModelWriter<>), typeof(ReadModelWriter<>));
        services.TryAddScoped(typeof(IReadModelMaintenance<>), typeof(ReadModelWriter<>));
        services.TryAddScoped<IBackgroundJobs, BackgroundJobs>();
        services.TryAddSingleton<JobStore>();
        services.TryAddSingleton<RebuildRunStore>();
        services.TryAddScoped<INumberGenerator, NumberGenerator>();
        services.TryAddScoped<AuditRecorder>();
        services.TryAddScoped<ReadAuditWriter>();
        services.TryAddScoped<IAuditContext>(provider => provider.GetRequiredService<AuditRecorder>());
        services.AddOptions<AuditOptions>();
        services.TryAddSingleton<JobExecutor>();
        services.TryAddSingleton<IQueryScopeFactory, QueryScopeFactory>();
        services.TryAddScoped<IIndependentDatabase, IndependentDatabase>();
        services.AddOptions<JobOptions>();
        services.AddOptions<MessagingOptions>();
        services.TryAddScoped<IAfterCommit>(provider => provider.GetRequiredService<CommandTransaction>());
        services.TryAddScoped<DomainEventDispatcher>();
        services.TryAddScoped<QueryVisibilityGuard>();
        services.TryAddScoped<IDataScopeSql, DataScopeSql>();
        return services;
    }

    /// <summary>注册模块的写入与只读查询数据库上下文</summary>
    public static IServiceCollection AddModuleDbContexts<TContext, TQueryContext, TQueryDb>(this IServiceCollection services)
        where TContext : ModuleDbContext
        where TQueryContext : ModuleQueryDbContext, TQueryDb
        where TQueryDb : class
    {
        ArgumentNullException.ThrowIfNull(services);
        if (typeof(TContext).IsAssignableTo(typeof(ModuleQueryDbContext)))
        {
            throw new InvalidOperationException($"{typeof(TContext).Name} 是查询上下文，写入上下文要直接继承 ModuleDbContext。");
        }

        // 禁池化（防过滤器泄漏跨请求权限），读写用独立连接池
        // 写库不启重试防事务重放，只读启用轻量重试与可选可见性守卫
        services.AddDbContext<TContext>((provider, options) =>
            AddFrameworkExtensions(
                provider, options.UseNpgsql(provider.GetRequiredService<DataSources>().Transactions(EntryOrigin(provider)))));
        services.AddDbContext<TQueryContext>((provider, options) =>
        {
            AddFrameworkExtensions(
                provider,
                options.UseNpgsql(
                provider.GetRequiredService<DataSources>().Reads(EntryOrigin(provider)),
                npgsql => npgsql.ExecutionStrategy(dependencies => new QueryRetryStrategy(dependencies))));
            if (provider.GetRequiredService<IOptions<DatabaseOptions>>().Value.CheckQueryVisibility)
            {
                options.AddInterceptors(provider.GetRequiredService<QueryVisibilityGuard>());
            }
        });
        services.AddScoped<TQueryDb>(provider => provider.GetRequiredService<TQueryContext>());
        services.AddScoped<IExportReader<TQueryDb>, ExportReader<TQueryDb, TQueryContext>>();
        services.AddSingleton(new ModuleWriteContext(ModuleNames.Of(typeof(TContext)), typeof(TContext)));
        services.AddSingleton(new ModuleQueryContext(ModuleNames.Of(typeof(TContext)), typeof(TQueryContext)));
        return services;
    }

    /// <summary>为聚合根注册通用仓储</summary>
    /// <remarks>仅适用按主键读写；需条件检索或批量更新请派生专用仓储</remarks>
    /// <param name="notFound">未找到时返回的错误</param>
    /// <param name="aggregate">包含的子实体查询，为空仅读聚合根</param>
    public static IServiceCollection AddRepository<TContext, TAggregate, TId>(
        this IServiceCollection services,
        Error notFound,
        Func<IQueryable<TAggregate>, IQueryable<TAggregate>>? aggregate = null)
        where TContext : ModuleDbContext
        where TAggregate : AggregateRoot<TId>
        where TId : struct, IStronglyTypedId
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(notFound);
        if (services.Any(d => d.ServiceType == typeof(IRepository<TAggregate, TId>)))
        {
            throw new InvalidOperationException($"{typeof(TAggregate).Name} 的仓储已经注册过了。");
        }

        services.AddScoped<IRepository<TAggregate, TId>>(
            provider => new ModuleRepository<TContext, TAggregate, TId>(provider.GetRequiredService<TContext>(), notFound, aggregate));
        return services;
    }

    internal static void AddFrameworkExtensions(IServiceProvider provider, DbContextOptionsBuilder options)
    {
        ((IDbContextOptionsBuilderInfrastructure)options).AddOrUpdateExtension(new KmicFunctionsExtension());
        options.AddInterceptors(provider.GetRequiredService<SlowQueryInterceptor>());
    }

    // 供 Operations 视图使用：由框架统一读写各模块框架表
    private static void AddOperationsAdminServices(this IServiceCollection services)
    {
        services.TryAddSingleton<IModuleJobStores, ModuleJobStores>();
        services.TryAddSingleton<IModuleMessageStores, ModuleMessageStores>();
        services.TryAddSingleton<IAbandonGuard, AbandonGuard>();
        services.TryAddSingleton<IMessageRouteAdmin, MessageRouteAdmin>();
        services.TryAddSingleton<IReadModelRebuildAdmin, RebuildAdmin>();
    }

    // 历史查询用工厂延迟解析 IActorReferences，使迁移程序等无 Identity 宿主也能建容器
    private static void AddModuleContextRegistries(this IServiceCollection services)
    {
        services.TryAddScoped<ModuleWriteContexts>();
        services.TryAddScoped<ModuleQueryContexts>();
        services.TryAddScoped<IStateHistoryQuery>(provider => new StateHistoryQuery(
            provider.GetRequiredService<ModuleQueryContexts>(), provider.GetRequiredService<IActorReferences>()));
    }

    private static CallOrigin EntryOrigin(IServiceProvider provider) => provider.GetRequiredService<ExecutionScope>().EntryOrigin;
}
