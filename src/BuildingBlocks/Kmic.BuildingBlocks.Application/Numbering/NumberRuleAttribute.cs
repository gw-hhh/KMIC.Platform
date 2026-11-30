namespace Kmic.BuildingBlocks.Application.Numbering;

/// <summary>声明业务编号规则</summary>
/// <remarks>格式模板支持日期占位符 {yyyy}、{yy}、{MM}、{dd}，至少 N 位的序号占位符 {seq:N}，以及分组键占位符 {partition}。</remarks>
[AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = false)]
public sealed class NumberRuleAttribute(string format) : Attribute
{
    public string Format { get; } = format;

    /// <summary>序号重置周期，须与格式中的日期占位符匹配</summary>
    public NumberReset Reset { get; init; }

    /// <summary>是否按分组键独立计数</summary>
    /// <remarks>启用时格式模板中必须包含 {partition} 占位符。</remarks>
    public bool Partitioned { get; init; }
}
