namespace Kmic.BuildingBlocks.Application.Authorization;

/// <summary>声明绕过数据范围校验</summary>
/// <remarks>用于调用 WithoutDataScope 或手写 SQL 查询受控表、且业务上无需范围过滤的处理器，须写明豁免原因。</remarks>
[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
public sealed class BypassesDataScopeAttribute(string reason) : Attribute
{
    public string Reason { get; } = reason;
}
