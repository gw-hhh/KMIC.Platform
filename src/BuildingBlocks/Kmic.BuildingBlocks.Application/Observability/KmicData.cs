using Microsoft.Extensions.Compliance.Classification;

namespace Kmic.BuildingBlocks.Application.Observability;

/// <summary>日志与审计数据分类，未标注字段默认按内部数据原样输出</summary>
public static class KmicData
{
    private const string Taxonomy = "Kmic";

    /// <summary>敏感凭据，日志脱敏为 ***，审计仅记“已修改”</summary>
    public static DataClassification Secret { get; } = new(Taxonomy, nameof(Secret));

    /// <summary>个人数据（手机号、邮箱、证件号、地址），按部分遮盖脱敏</summary>
    public static DataClassification Personal { get; } = new(Taxonomy, nameof(Personal));

    /// <summary>内部数据，包含内部 ID 与业务编号，输出时原样保留</summary>
    public static DataClassification Internal { get; } = new(Taxonomy, nameof(Internal));
}
