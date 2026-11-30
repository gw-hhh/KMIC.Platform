using Npgsql;

namespace Kmic.BuildingBlocks.Infrastructure.Persistence;

public static class KmicConnectionString
{
    private const string GssEncryptionKey = "Gss Encryption Mode";

    /// <summary>规范化并校验数据库连接串</summary>
    /// <remarks>未显式指定时默认禁用 GSS 加密协商；若启用了 Include Error Detail 将直接抛异常，防止错误行数据随异常写入日志。</remarks>
    public static string Normalize(string connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            return connectionString;
        }

        var builder = new NpgsqlConnectionStringBuilder(connectionString);
        if (builder.IncludeErrorDetail)
        {
            throw new InvalidOperationException(
                "连接串中的 Include Error Detail 必须关闭：数据库错误详情会携带出错行数据（如重复的邮箱、手机号），可能随异常写入日志。");
        }

        if (!builder.ShouldSerialize(GssEncryptionKey))
        {
            builder.GssEncryptionMode = GssEncryptionMode.Disable;
        }

        return builder.ConnectionString;
    }
}
