namespace Kmic.BuildingBlocks.Application.Authorization;

/// <summary>声明绕过数据范围校验，查询受控表却无需过滤时须标注并写明原因</summary>
[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
public sealed class BypassesDataScopeAttribute(string reason) : Attribute
{
    public string Reason { get; } = reason;
}
