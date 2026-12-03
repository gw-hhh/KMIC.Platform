using Microsoft.Extensions.Compliance.Classification;

namespace Kmic.BuildingBlocks.Application.Observability;

/// <summary>标为内部数据（如内部 ID、业务编号），日志与审计中原样输出</summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter, AllowMultiple = false, Inherited = true)]
public sealed class InternalDataAttribute() : DataClassificationAttribute(KmicData.Internal);
