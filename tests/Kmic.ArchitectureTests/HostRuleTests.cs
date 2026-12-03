using System.Text.RegularExpressions;
using Kmic.ArchitectureTests.Support;
using Kmic.BuildingBlocks.Infrastructure.Modules;
using Shouldly;

namespace Kmic.ArchitectureTests;

public sealed partial class HostRuleTests
{
    // 管道行为的执行顺序，宿主在 AddMediator 中按此顺序注册
    private static readonly string[] _expectedBehaviors =
    [
        "LoggingBehavior", "ExceptionTranslationBehavior", "FeatureGateBehavior", "ValidationBehavior", "AuthorizationBehavior",
        "ReadAuditBehavior", "IdempotencyBehavior", "TransactionBehavior",
    ];

    private static string ProgramText => File.ReadAllText(Path.Combine(ProductAssemblies.RepositoryRoot(), "src", "Hosts", "Kmic.Api", "Program.cs"));

    [GeneratedRegex(@"typeof\((?<name>\w+)<,>\)", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex BehaviorPattern();

    [Fact]
    public void Host_DeclaresThePipelineBehaviorsInTheAgreedOrder() =>
        BehaviorPattern().Matches(ProgramText).Select(m => m.Groups["name"].Value).ShouldBe(_expectedBehaviors);

    [Fact]
    public void EveryModuleRegistrationClass_IsRegisteredInTheHost()
    {
        var modules = ProductAssemblies.Of(Layer.Infrastructure)
            .SelectMany(a => a.Assembly.GetTypes())
            .Where(t => t is { IsClass: true, IsAbstract: false } && typeof(IModule).IsAssignableFrom(t))
            .Select(t => t.Name)
            .ToList();

        modules.ShouldNotBeEmpty();
        foreach (var module in modules)
        {
            ProgramText.ShouldContain($"AddModule<{module},", Case.Sensitive, $"{module} 未在 Kmic.Api 的 Program.cs 中注册。");
        }
    }

    [Fact]
    public void EveryModuleRegistrationClass_IsListedInTheMigrationRunner()
    {
        var program = File.ReadAllText(Path.Combine(ProductAssemblies.RepositoryRoot(), "src", "Hosts", "Kmic.MigrationRunner", "Program.cs"));
        var modules = ProductAssemblies.Of(Layer.Infrastructure)
            .SelectMany(a => a.Assembly.GetTypes())
            .Where(t => t is { IsClass: true, IsAbstract: false } && typeof(IModule).IsAssignableFrom(t))
            .Select(t => t.Name)
            .ToList();

        modules.ShouldNotBeEmpty();
        foreach (var module in modules)
        {
            program.ShouldContain($".Add<{module}>(", Case.Sensitive, $"{module} 未在 Kmic.MigrationRunner 的 Program.cs 中注册。");
        }
    }

    [Fact]
    public void OnlyTheRootHasAnEditorConfig()
    {
        var root = ProductAssemblies.RepositoryRoot();
        var found = EnumerateEditorConfigs(root)
            .Select(f => Path.GetRelativePath(root, f))
            .Where(f => !string.Equals(f, ".editorconfig", StringComparison.Ordinal));

        found.ShouldBeEmpty();
    }

    // 遍历时直接跳过构建产物与前端依赖目录，避免扫入海量 node_modules 文件
    private static IEnumerable<string> EnumerateEditorConfigs(string root)
    {
        HashSet<string> skipped = new(StringComparer.OrdinalIgnoreCase)
        {
            ".git", "bin", "obj", "node_modules", "dist", "artifacts", "TestResults", ".local",
        };
        var pending = new Stack<string>();
        pending.Push(root);
        while (pending.Count > 0)
        {
            var current = pending.Pop();
            foreach (var file in Directory.EnumerateFiles(current, ".editorconfig"))
            {
                yield return file;
            }

            foreach (var dir in Directory.EnumerateDirectories(current))
            {
                if (!skipped.Contains(Path.GetFileName(dir)))
                {
                    pending.Push(dir);
                }
            }
        }
    }
}
