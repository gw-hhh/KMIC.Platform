namespace Kmic.BuildingBlocks.Infrastructure.SecurityEvents;

/// <summary>安全事件表名与建表脚本定义，归属 Identity 模块并由其迁移创建</summary>
public static class SecurityEventTable
{
    public const string Name = """
        "Identity"."SecurityEvent"
        """;

    /// <summary>安全事件表建表 SQL，包含索引、表注释及收回运行账号更新与删除权限的语句</summary>
    public const string CreateSql = """
        CREATE TABLE "Identity"."SecurityEvent" (
            "Id" uuid NOT NULL,
            "OccurredAt" timestamptz NOT NULL,
            "Type" varchar(100) NOT NULL,
            "Severity" smallint NOT NULL,
            "Reason" varchar(200),
            "UserId" uuid,
            "ActualUserId" uuid,
            "RoleId" uuid,
            "SessionId" uuid,
            "AttemptedAccount" varchar(100),
            "ClientIp" inet,
            "UserAgent" varchar(500),
            "ResourceType" varchar(200),
            "ResourceId" uuid,
            "Details" jsonb,
            "TraceId" varchar(32) NOT NULL,
            CONSTRAINT "PK_SecurityEvent" PRIMARY KEY ("Id"));
        CREATE INDEX "IX_SecurityEvent_UserId_OccurredAt" ON "Identity"."SecurityEvent" ("UserId", "OccurredAt" DESC);
        CREATE INDEX "IX_SecurityEvent_ClientIp_OccurredAt" ON "Identity"."SecurityEvent" ("ClientIp", "OccurredAt" DESC);
        CREATE INDEX "IX_SecurityEvent_Type_OccurredAt" ON "Identity"."SecurityEvent" ("Type", "OccurredAt" DESC);
        COMMENT ON TABLE "Identity"."SecurityEvent" IS '安全事件：登录失败、越权访问、授权配置变更，只追加';
        REVOKE UPDATE, DELETE ON TABLE "Identity"."SecurityEvent" FROM kmic_runtime;
        """;
}
