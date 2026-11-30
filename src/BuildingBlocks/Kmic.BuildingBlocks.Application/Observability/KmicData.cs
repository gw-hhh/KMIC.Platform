using Microsoft.Extensions.Compliance.Classification;

namespace Kmic.BuildingBlocks.Application.Observability;

/// <summary>日志与审计共用的数据分类定义</summary>
/// <remarks>未显式标注分类的字段默认按内部数据原样输出，敏感信息须显式标注对应的分类特性。</remarks>
public static class KmicData
{
    private const string Taxonomy = "Kmic";

    /// <summary>敏感凭据，包含密码、令牌、密钥与验证码</summary>
    /// <remarks>日志中脱敏为 ***，审计中仅记录“已修改”。</remarks>
    public static DataClassification Secret { get; } = new(Taxonomy, nameof(Secret));

    /// <summary>个人数据，包含手机号、邮箱、证件号与地址</summary>
    /// <remarks>输出时按部分遮盖规则处理，例如 138****5678。</remarks>
    public static DataClassification Personal { get; } = new(Taxonomy, nameof(Personal));

    /// <summary>内部数据，包含内部 ID 与业务编号，输出时原样保留</summary>
    public static DataClassification Internal { get; } = new(Taxonomy, nameof(Internal));
}
