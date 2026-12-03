namespace Kmic.BuildingBlocks.Infrastructure.Persistence;

/// <summary>常用小数精度预设，仅作默认参考，业务字段有明确口径时应单独指定</summary>
public static class Precisions
{
    public static readonly DecimalPrecision Amount = new(18, 2);

    public static readonly DecimalPrecision UnitPrice = new(18, 4);

    public static readonly DecimalPrecision Quantity = new(18, 4);

    /// <summary>比率精度，适用于税率、折扣率等场景</summary>
    public static readonly DecimalPrecision Rate = new(9, 6);
}
