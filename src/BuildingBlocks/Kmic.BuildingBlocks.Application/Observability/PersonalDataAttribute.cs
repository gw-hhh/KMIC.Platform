using Microsoft.Extensions.Compliance.Classification;

namespace Kmic.BuildingBlocks.Application.Observability;

/// <summary>将数据分类标为个人数据，例如手机号、邮箱、证件号或地址</summary>
/// <remarks>输出至日志与审计时将执行部分遮盖脱敏。</remarks>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter, AllowMultiple = false, Inherited = true)]
public sealed class PersonalDataAttribute() : DataClassificationAttribute(KmicData.Personal);
