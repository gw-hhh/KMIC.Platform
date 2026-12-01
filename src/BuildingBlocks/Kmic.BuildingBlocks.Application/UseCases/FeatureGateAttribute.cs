namespace Kmic.BuildingBlocks.Application.UseCases;

/// <summary>声明用例受功能开关控制，开关关闭时拒绝执行</summary>
/// <remarks>开关名格式为 <c>{模块}.{功能}</c>（如 <c>Sample.NewImport</c>），开启后仍按权限点授权。</remarks>
[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
public sealed class FeatureGateAttribute(string name) : Attribute
{
    public string Name { get; } = name;
}
