using Microsoft.Extensions.Compliance.Classification;

namespace Kmic.BuildingBlocks.Application.Observability;

/// <summary>将数据分类标为内部数据，例如内部 ID 或业务编号</summary>
/// <remarks>符合此分类的数据在日志与审计中原样输出。</remarks>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter, AllowMultiple = false, Inherited = true)]
public sealed class InternalDataAttribute() : DataClassificationAttribute(KmicData.Internal);
