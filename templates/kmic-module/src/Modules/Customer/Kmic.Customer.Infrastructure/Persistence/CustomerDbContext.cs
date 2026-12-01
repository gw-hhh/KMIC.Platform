using Kmic.BuildingBlocks.Infrastructure.Persistence;
using Kmic.Customer.Contracts;
using Microsoft.EntityFrameworkCore;

namespace Kmic.Customer.Infrastructure.Persistence;

// 写入上下文，供命令处理器通过仓储操作聚合
internal sealed class CustomerDbContext(DbContextOptions<CustomerDbContext> options, ModuleDbContextServices services)
    : ModuleDbContext(options, services)
{
    public override string Module => CustomerModuleInfo.Name;

    protected override void ConfigureModuleConventions(ModelConfigurationBuilder configurationBuilder)
    {
        // 定义强类型 ID 后，在 CustomerIdConverters 标注 [EfCoreConverter<XxxId>] 并在此注册
    }
}
