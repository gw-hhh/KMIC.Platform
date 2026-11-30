namespace Kmic.BuildingBlocks.Infrastructure.Persistence;

/// <summary>数据库连接与运行期行为配置</summary>
/// <remarks>规划连接池上限时，需确保所有实例的事务池、读池、流式池与每实例预留连接之和不超过数据库的 max_connections。</remarks>
public sealed class DatabaseOptions
{
    public const string Section = "Kmic:Database";

    /// <summary>运行账号连接串</summary>
    public string ConnectionString
    {
        get;
        set => field = KmicConnectionString.Normalize(value);
    } = "";

    /// <summary>迁移账号连接串</summary>
    /// <remarks>仅用于开发环境自动迁移，未配置时回退至运行账号；生产迁移由 Kmic.MigrationRunner 单独执行。</remarks>
    public string MigrationConnectionString
    {
        get;
        set => field = KmicConnectionString.Normalize(value);
    } = "";

    /// <summary>启动时是否自动执行数据库迁移，开发环境默认开启</summary>
    public bool AutoMigrate { get; set; }

    /// <summary>是否检测查询漏读当前事务中未保存的修改</summary>
    /// <remarks>启用后每次查询会额外执行变更检测，生产环境应保持关闭。</remarks>
    public bool CheckQueryVisibility { get; set; }

    /// <summary>HTTP 请求连接池配置</summary>
    public DatabasePoolOptions Api { get; set; } = new() { TxMaxPoolSize = 30, ReadMaxPoolSize = 20 };

    /// <summary>后台处理连接池配置</summary>
    public DatabasePoolOptions Worker { get; set; } = new() { TxMaxPoolSize = 12, ReadMaxPoolSize = 8, StreamMaxPoolSize = 2 };
}
