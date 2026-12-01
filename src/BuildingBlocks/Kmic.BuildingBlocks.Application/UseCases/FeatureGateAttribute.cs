namespace Kmic.BuildingBlocks.Application.UseCases;

/// <summary>声明用例功能开关（格式 {模块}.{功能}），关闭时拒绝，开启后仍鉴权</summary>
[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
public sealed class FeatureGateAttribute(string name) : Attribute
{
    public string Name { get; } = name;
}
