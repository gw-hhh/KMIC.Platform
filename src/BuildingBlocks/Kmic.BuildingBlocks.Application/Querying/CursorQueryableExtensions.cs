using System.Globalization;
using System.Linq.Expressions;
using System.Reflection;
using Kmic.BuildingBlocks.Domain.Errors;
using Kmic.BuildingBlocks.Domain.Identifiers;
using Kmic.BuildingBlocks.Domain.Results;
using Microsoft.EntityFrameworkCore;

namespace Kmic.BuildingBlocks.Application.Querying;

/// <summary>游标分页扩展，按“排序键 + ID”复合顺序向后推进且不统计总数</summary>
public static class CursorQueryableExtensions
{
    /// <summary>按强类型 ID 执行游标分页查询</summary>
    public static Task<Result<CursorPage<T>>> ToCursorPageAsync<T, TKey, TId>(
        this IQueryable<T> source,
        CursorRequest request,
        ICursorProtector protector,
        Expression<Func<T, TKey>> key,
        Expression<Func<T, TId>> id,
        bool descending,
        CancellationToken ct)
        where TKey : struct, IComparable<TKey>, IFormattable
        where TId : struct, IStronglyTypedId, IComparable<TId> =>
        ToCursorPageCoreAsync(source, request, protector, key, id, descending, StronglyTypedIds<TId>.FromGuid, value => value.Value, ct);

    /// <summary>按 Guid ID 执行游标分页查询，适用于原生 SQL 映射的只读行类型</summary>
    public static Task<Result<CursorPage<T>>> ToCursorPageAsync<T, TKey>(
        this IQueryable<T> source,
        CursorRequest request,
        ICursorProtector protector,
        Expression<Func<T, TKey>> key,
        Expression<Func<T, Guid>> id,
        bool descending,
        CancellationToken ct)
        where TKey : struct, IComparable<TKey>, IFormattable =>
        ToCursorPageCoreAsync(source, request, protector, key, id, descending, value => value, value => value, ct);

    private static async Task<Result<CursorPage<T>>> ToCursorPageCoreAsync<T, TKey, TId>(
        IQueryable<T> source,
        CursorRequest request,
        ICursorProtector protector,
        Expression<Func<T, TKey>> key,
        Expression<Func<T, TId>> id,
        bool descending,
        Func<Guid, TId> fromGuid,
        Func<TId, Guid> toGuid,
        CancellationToken ct)
        where TKey : struct, IComparable<TKey>, IFormattable
        where TId : struct, IComparable<TId>
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(protector);
        ArgumentNullException.ThrowIfNull(key);
        ArgumentNullException.ThrowIfNull(id);

        if (request.Limit is < 1 or > CursorRequest.MaxLimit)
        {
            return CommonErrors.ValidationFailedWith([new FieldError("limit", "Range", $"每页数量必须在 1 到 {CursorRequest.MaxLimit} 之间")]);
        }

        var query = source;
        if (request.After is { Length: > 0 } after)
        {
            if (!protector.TryUnprotect(after, out var keyText, out var lastId) || !TryParse<TKey>(keyText, out var lastKey))
            {
                return CommonErrors.ValidationFailedWith([new FieldError("after", "InvalidCursor", "游标无效或已被修改")]);
            }

            query = ProjectionOrdering.Where(query, After(key, id, lastKey, fromGuid(lastId), descending));
        }

        // 始终以 ID 作为次级决胜键，确保排序键存在重复值时分页边界稳定且不漏行
        var ordered = ProjectionOrdering.Order(query, [new SortKey(key, descending), new SortKey(id, descending)]);
        // 多取 1 条用于探测是否存在下一页，无需额外执行 COUNT 查询
        var rows = await ordered.Take(request.Limit + 1).ToListAsync(ct);
        var hasMore = rows.Count > request.Limit;
        var items = hasMore ? rows.Take(request.Limit).ToList() : rows;
        string? next = null;
        if (hasMore)
        {
            var last = items[^1];
            next = protector.Protect(Format(key.Compile()(last)), toGuid(id.Compile()(last)));
        }

        return new CursorPage<T>(items, next);
    }

    // 构造复合游标谓词：key 严格推进，或 key 相等时由 ID 严格推进，保证翻页不重不漏
    private static Expression<Func<T, bool>> After<T, TKey, TId>(Expression<Func<T, TKey>> key, Expression<Func<T, TId>> id, TKey lastKey, TId lastId, bool descending)
        where TKey : struct
        where TId : struct, IComparable<TId>
    {
        var row = Expression.Parameter(typeof(T), "row");
        var rowKey = new ParameterReplacer(row).Visit(key.Body);
        var rowId = new ParameterReplacer(row).Visit(id.Body);
        var keyConstant = Expression.Constant(lastKey, typeof(TKey));
        var idComparison = Expression.Call(rowId, typeof(TId).GetMethod(nameof(IComparable<>.CompareTo), [typeof(TId)])!, Expression.Constant(lastId, typeof(TId)));
        var zero = Expression.Constant(0);

        var keyBeyond = descending ? Expression.LessThan(rowKey, keyConstant) : Expression.GreaterThan(rowKey, keyConstant);
        var idBeyond = descending ? Expression.LessThan(idComparison, zero) : Expression.GreaterThan(idComparison, zero);
        var body = Expression.OrElse(keyBeyond, Expression.AndAlso(Expression.Equal(rowKey, keyConstant), idBeyond));
        return Expression.Lambda<Func<T, bool>>(body, row);
    }

    // 日期时间采用往返 ISO 8601 格式，防止毫秒或偏移精度在文本编解码后丢失导致分页错位
    private static string Format<TKey>(TKey value)
        where TKey : IFormattable =>
        value switch
        {
            DateTimeOffset moment => moment.ToString("O", CultureInfo.InvariantCulture),
            DateTime moment => moment.ToString("O", CultureInfo.InvariantCulture),
            _ => value.ToString(null, CultureInfo.InvariantCulture),
        };

    private static bool TryParse<TKey>(string text, out TKey value)
        where TKey : struct
    {
        value = default;
        if (typeof(TKey) == typeof(DateTimeOffset))
        {
            var ok = DateTimeOffset.TryParseExact(text, "O", CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var moment);
            value = ok ? (TKey)(object)moment : default;
            return ok;
        }

        if (typeof(TKey) == typeof(DateTime))
        {
            var ok = DateTime.TryParseExact(text, "O", CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var moment);
            value = ok ? (TKey)(object)moment : default;
            return ok;
        }

        if (typeof(TKey) == typeof(long))
        {
            var ok = long.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var number);
            value = ok ? (TKey)(object)number : default;
            return ok;
        }

        if (typeof(TKey) == typeof(int))
        {
            var ok = int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var number);
            value = ok ? (TKey)(object)number : default;
            return ok;
        }

        throw new NotSupportedException($"游标分页不支持 {typeof(TKey).Name} 作为排序键，请使用 DateTimeOffset、DateTime、int 或 long。");
    }

    // 统一两个选择器的参数表达式，便于合并谓词并由 EF 翻译
    private sealed class ParameterReplacer(ParameterExpression replacement) : ExpressionVisitor
    {
        protected override Expression VisitParameter(ParameterExpression node) => replacement;
    }

    // 强类型 ID 由 Vogen 生成并带 From(Guid) 工厂方法，翻页时须将游标中的 Guid 还原为强类型 ID 以匹配列类型
    private static class StronglyTypedIds<TId>
        where TId : struct, IStronglyTypedId
    {
        public static readonly Func<Guid, TId> FromGuid = typeof(TId).GetMethod("From", BindingFlags.Public | BindingFlags.Static, [typeof(Guid)])
            ?.CreateDelegate<Func<Guid, TId>>()
            ?? throw new InvalidOperationException($"{typeof(TId).Name} 缺少 From(Guid) 静态方法，游标分页要求强类型 ID 由 Vogen 生成。");
    }
}
