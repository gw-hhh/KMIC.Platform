using System.Collections.Frozen;
using System.Reflection;
using System.Text.RegularExpressions;
using Kmic.BuildingBlocks.Application.UseCases;

namespace Kmic.BuildingBlocks.Application.Authorization;

public sealed partial class PermissionCatalog
{
    private readonly FrozenDictionary<string, PermissionDefinition> _byCode;

    private PermissionCatalog(IEnumerable<PermissionDefinition> permissions) =>
        _byCode = permissions.ToFrozenDictionary(p => p.Code, StringComparer.Ordinal);

    public IReadOnlyCollection<PermissionDefinition> All => _byCode.Values;

    public static PermissionCatalog FromAssemblies(IEnumerable<Assembly> assemblies)
    {
        ArgumentNullException.ThrowIfNull(assemblies);
        return Build(assemblies.Distinct().SelectMany(a => a.GetTypes()).Where(t => t.IsDefined(typeof(PermissionGroupAttribute), inherit: false)));
    }

    public static PermissionCatalog Build(IEnumerable<Type> groupTypes)
    {
        ArgumentNullException.ThrowIfNull(groupTypes);

        var problems = new List<string>();
        var permissions = new List<PermissionDefinition>();
        foreach (var type in groupTypes.Distinct())
        {
            permissions.AddRange(ReadGroup(type, problems));
        }

        foreach (var duplicated in permissions.GroupBy(p => p.Code, StringComparer.Ordinal).Where(g => g.Count() > 1))
        {
            problems.Add($"权限点 {duplicated.Key} 重复声明。");
        }

        // 校验历史更名映射：旧编码必须已停用且不得被多个现行权限点同时继承，避免启动同步时映射歧义
        var codes = permissions.Select(p => p.Code).ToHashSet(StringComparer.Ordinal);
        foreach (var renamed in permissions.Where(p => p.RenamedFrom is not null))
        {
            if (!CodePattern().IsMatch(renamed.RenamedFrom!))
            {
                problems.Add($"权限点 {renamed.Code} 的 RenamedFrom {renamed.RenamedFrom} 不符合“模块.资源.动作”格式。");
            }
            else if (codes.Contains(renamed.RenamedFrom!))
            {
                problems.Add($"权限点 {renamed.Code} 的 RenamedFrom {renamed.RenamedFrom} 是现在还在用的权限点。");
            }
        }

        foreach (var duplicated in permissions.Where(p => p.RenamedFrom is not null).GroupBy(p => p.RenamedFrom, StringComparer.Ordinal).Where(g => g.Count() > 1))
        {
            problems.Add($"RenamedFrom {duplicated.Key} 被多个权限点使用。");
        }

        foreach (var duplicated in permissions.GroupBy(p => (p.Module, p.Group, p.DisplayName)).Where(g => g.Count() > 1))
        {
            problems.Add($"分组“{duplicated.Key.Group}”中显示名“{duplicated.Key.DisplayName}”重复。");
        }

        if (problems.Count > 0)
        {
            throw new DeclarationException("权限点声明", problems);
        }

        return new PermissionCatalog(permissions);
    }

    public bool Contains(string code) => _byCode.ContainsKey(code);

    /// <summary>核对用例与外部引用的权限点是否存在，并校验敏感权限是否已声明审计</summary>
    public void Verify(UseCaseCatalog useCases, IEnumerable<PermissionReference> references)
    {
        ArgumentNullException.ThrowIfNull(useCases);
        ArgumentNullException.ThrowIfNull(references);

        var problems = new List<string>();
        var used = new HashSet<string>(StringComparer.Ordinal);
        foreach (var useCase in useCases.All)
        {
            if (useCase.Permission is not { } code)
            {
                continue;
            }

            used.Add(code);
            if (!_byCode.TryGetValue(code, out var permission))
            {
                problems.Add($"{useCase.Name}：[RequirePermission] 引用的权限点 {code} 不存在。");
            }
            else if (permission.Sensitive && !IsAudited(useCase))
            {
                // 敏感权限点必须强制留存审计轨迹，且命令与查询使用不同的审计特性
                var required = useCase.Kind == MessageKind.Command ? "[Audited]" : "[AuditedRead]";
                problems.Add($"{useCase.Name}：需要敏感权限点 {code}，必须 {required}。");
            }
        }

        foreach (var reference in references.Distinct())
        {
            used.Add(reference.Permission);
            if (!_byCode.ContainsKey(reference.Permission))
            {
                problems.Add($"{reference.Source}：引用的权限点 {reference.Permission} 不存在。");
            }
        }

        // 拒绝孤立声明的权限点，防止权限点改名或下线后在目录中遗留死代码
        problems.AddRange(_byCode.Keys.Where(code => !used.Contains(code)).Order(StringComparer.Ordinal)
            .Select(code => $"权限点 {code} 没有被任何用例或资源动作使用。"));

        if (problems.Count > 0)
        {
            throw new DeclarationException("权限点声明", problems);
        }
    }

    private static bool IsAudited(UseCase useCase) =>
        useCase.Kind == MessageKind.Command ? useCase.Audited == true : useCase.AuditedRead;

    private static IEnumerable<PermissionDefinition> ReadGroup(Type type, List<string> problems)
    {
        var group = type.GetCustomAttribute<PermissionGroupAttribute>()!;
        foreach (var field in type.GetFields(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly))
        {
            var attribute = field.GetCustomAttribute<PermissionAttribute>();
            if (!field.IsLiteral || field.FieldType != typeof(string) || attribute is null)
            {
                problems.Add($"{type.Name}.{field.Name}：权限点必须是标注了 [Permission] 的 string 常量。");
                continue;
            }

            var code = (string)field.GetRawConstantValue()!;
            if (!CodePattern().IsMatch(code))
            {
                problems.Add($"{type.Name}.{field.Name}：权限点 {code} 不符合“模块.资源.动作”格式（三段，每段大驼峰）。");
                continue;
            }

            if (!code.StartsWith(group.Module + ".", StringComparison.Ordinal))
            {
                problems.Add($"{type.Name}.{field.Name}：权限点 {code} 的第一段必须是本模块名 {group.Module}。");
                continue;
            }

            yield return new PermissionDefinition(code, group.Module, group.DisplayName, attribute.DisplayName, attribute.Sensitive, attribute.RenamedFrom);
        }
    }

    [GeneratedRegex(@"^[A-Z][A-Za-z0-9]*(\.[A-Z][A-Za-z0-9]*){2}$", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 100)]
    private static partial Regex CodePattern();
}
