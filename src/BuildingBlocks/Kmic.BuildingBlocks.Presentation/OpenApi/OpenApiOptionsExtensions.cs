using System.Collections.Concurrent;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using Kmic.BuildingBlocks.Application;
using Kmic.BuildingBlocks.Domain.Identifiers;
using Microsoft.AspNetCore.OpenApi;

namespace Kmic.BuildingBlocks.Presentation.OpenApi;

public static class OpenApiOptionsExtensions
{
    /// <summary>注册 OpenAPI 约定，须由宿主在 AddOpenApi 中调用</summary>
    public static OpenApiOptions AddKmicConventions(this OpenApiOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        // 架构名对应前端类型名且须全局唯一，冲突时直接抛错而非静默合并
        var names = new ConcurrentDictionary<string, Type>(StringComparer.Ordinal);
        options.CreateSchemaReferenceId = type =>
        {
            var id = ReferenceId(type);
            return id is null || names.GetOrAdd(id, type.Type) == type.Type
                ? id
                : throw new DeclarationException($"OpenAPI 架构名“{id}”被 {names[id].FullName} 与 {type.Type.FullName} 重复使用。架构名须全局唯一，请在类名中体现资源名或用例名。");
        };
        options.AddSchemaTransformer(new KmicSchemaTransformer());
        options.AddOperationTransformer(new KmicOperationTransformer());
        options.AddDocumentTransformer(new KmicDocumentTransformer());
        return options;
    }

    private static string? ReferenceId(JsonTypeInfo type)
    {
        if (EnumerationSchemas.IsEnumeration(type.Type))
        {
            return type.Type.Name;
        }

        // 强类型 ID 与 JsonElement 直接内联不建架构；取底层类型避免可空 JsonElement 冲突
        var underlying = Nullable.GetUnderlyingType(type.Type) ?? type.Type;
        return typeof(IStronglyTypedId).IsAssignableFrom(underlying) || underlying == typeof(JsonElement)
            ? null
            : OpenApiOptions.CreateDefaultSchemaReferenceId(type);
    }
}
