namespace Kmic.BuildingBlocks.Application.UseCases;

/// <summary>声明命令无需幂等校验并说明原因</summary>
/// <remarks>适用于 Create、Submit、Approve 等不要求请求幂等去重的命令。</remarks>
[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
public sealed class NotIdempotentAttribute(string reason) : Attribute
{
    public string Reason { get; } = reason;
}
