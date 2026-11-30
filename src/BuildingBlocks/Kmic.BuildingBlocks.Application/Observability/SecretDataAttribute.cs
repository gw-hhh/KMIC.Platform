using Microsoft.Extensions.Compliance.Classification;

namespace Kmic.BuildingBlocks.Application.Observability;

/// <summary>将数据分类标为敏感凭据，例如密码、令牌、密钥或验证码</summary>
/// <remarks>在日志中将统一替换为固定掩码 ***。</remarks>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter, AllowMultiple = false, Inherited = true)]
public sealed class SecretDataAttribute() : DataClassificationAttribute(KmicData.Secret);
