using Microsoft.CodeAnalysis;

namespace Kmic.BuildingBlocks.Analyzers.Common;

internal static class Rules
{
    public const string DomainCategory = "Kmic.Domain";
    public const string GeneralCategory = "Kmic.General";
    public const string DataCategory = "Kmic.Data";

    // 统一按 Error 级别创建：message 说明位置与修法，description 说明规则原因
    public static DiagnosticDescriptor Create(string id, string category, string title, string message, string description, params string[] customTags) =>
        new(id, title, message, category, DiagnosticSeverity.Error, isEnabledByDefault: true, description, customTags: customTags);

    // 排除只读接口、Immutable 与 Frozen 集合
    public static bool IsMutableCollection(ITypeSymbol type)
    {
        if (type is IArrayTypeSymbol)
        {
            return true;
        }

        if (type is not INamedTypeSymbol named || IsReadOnlyCollectionType(named))
        {
            return false;
        }

        return IsCollectionInterface(named) || named.AllInterfaces.Any(IsCollectionInterface);
    }

    // 排除 string：string 虽实现 IEnumerable，但按标量值处理
    public static bool IsCollection(ITypeSymbol type) =>
        type.SpecialType != SpecialType.System_String
        && (type is IArrayTypeSymbol
            || type.AllInterfaces.Any(i => i.SpecialType == SpecialType.System_Collections_IEnumerable)
            || type.SpecialType == SpecialType.System_Collections_IEnumerable);

    private static bool IsReadOnlyCollectionType(INamedTypeSymbol type)
    {
        var ns = type.ContainingNamespace?.ToDisplayString();
        return string.Equals(ns, "System.Collections.Immutable", StringComparison.Ordinal)
            || string.Equals(ns, "System.Collections.Frozen", StringComparison.Ordinal)
            || type.Name.StartsWith("IReadOnly", StringComparison.Ordinal)
            || type.Name.StartsWith("ReadOnly", StringComparison.Ordinal);
    }

    private static bool IsCollectionInterface(INamedTypeSymbol type) =>
        type.OriginalDefinition.SpecialType is SpecialType.System_Collections_Generic_ICollection_T
        || string.Equals(type.OriginalDefinition.ToDisplayString(), "System.Collections.ICollection", StringComparison.Ordinal);
}
