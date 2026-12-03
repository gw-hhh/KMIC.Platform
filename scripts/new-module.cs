#:property RestorePackagesWithLockFile=false

// 创建业务模块骨架：dotnet run scripts/new-module.cs -- <模块名> <编号>
// 执行前须先在 docs/modules/README.md 登记模块名、中文名与编号
// 脚本会自动生成项目骨架、更新解决方案与宿主/迁移/架构测试引用、编译并生成含 schema 初始化的初始迁移
// 完成后按模块设计实现业务用例，再运行 dotnet run scripts/check.cs -- --fix
using System.Diagnostics;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

if (args.Length != 2 || !int.TryParse(args[1], CultureInfo.InvariantCulture, out var number))
{
    Console.WriteLine("用法：dotnet run scripts/new-module.cs -- <模块名> <编号>");
    return 2;
}

const string MigrationRunner = "Kmic.MigrationRunner";

var module = args[0];
var root = FindRepositoryRoot();
var (problems, displayName) = Validate(root, module, number);
if (problems.Count > 0)
{
    problems.ForEach(p => Console.WriteLine($"   {p}"));
    return 1;
}

// 显式指定 Kmic.slnx，避免向上查找其他解决方案
var steps = new (string Name, Func<int> Run)[]
{
    ("安装并运行模板", () => Template(root, module, displayName)),
    ("加入解决方案", () => AddToSolution(root, module)),
    ("宿主、迁移程序与架构测试引用新模块并登记", () => Register(root, module)),
    ("编译", () => Run(root, "dotnet", "build Kmic.slnx --nologo")),
    ("还原本地工具（dotnet-ef）", () => Run(root, "dotnet", "tool restore")),
    ("生成初始迁移", () => Migration(root, module)),
    ("修复编码与换行", () => Normalize(root, module)),
};

foreach (var (name, run) in steps)
{
    Console.WriteLine($"== {name}");
    var exitCode = run();
    if (exitCode != 0)
    {
        Console.WriteLine($"== 失败：{name}（退出码 {exitCode}）");
        return exitCode;
    }
}

Console.WriteLine($"== 模块 {module} 已创建。下一步：按模块设计逐个实现用例，并运行 dotnet run scripts/check.cs -- --fix");
return 0;

static string FindRepositoryRoot()
{
    var directory = new DirectoryInfo(Environment.CurrentDirectory);
    while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "Kmic.slnx")))
    {
        directory = directory.Parent;
    }

    return directory?.FullName ?? throw new InvalidOperationException("找不到 Kmic.slnx，请在仓库目录下运行。");
}

// 检查模块名称、编号和登记情况，避免与已有模块冲突；同时取出登记的中文名
static (List<string> Problems, string DisplayName) Validate(string root, string module, int number)
{
    var problems = new List<string>();
    if (!Regex.IsMatch(module, "^[A-Z][A-Za-z0-9]*$", RegexOptions.CultureInvariant, TimeSpan.FromSeconds(1)))
    {
        problems.Add("模块名须为大驼峰格式的单个英文名词，如 Sales。");
    }

    if (string.Equals(module, "BuildingBlocks", StringComparison.Ordinal) || string.Equals(module, "Customer", StringComparison.Ordinal))
    {
        problems.Add($"{module} 是保留名。");
    }

    if (number is < 10 or > 99 or (> 89 and < 99))
    {
        problems.Add("编号范围：10～19 为平台模块，20～89 为业务模块，99 为参考模块。");
    }

    var registry = File.ReadAllLines(Path.Combine(root, "docs", "modules", "README.md"));
    var row = registry.FirstOrDefault(l => l.StartsWith($"| {module} |", StringComparison.Ordinal));
    if (row is null)
    {
        problems.Add($"请先在 docs/modules/README.md 登记表中注册 {module}。");
    }
    else if (!row.Contains($"| {number} |", StringComparison.Ordinal))
    {
        problems.Add($"登记表中 {module} 的编号与输入 {number} 不一致。");
    }

    // 列的顺序：模块 | 中文名 | schema | 编号 | …
    var displayName = row?.Split('|', StringSplitOptions.TrimEntries) is [_, _, var name, ..] ? name : "";
    if (row is not null && displayName.Length == 0)
    {
        problems.Add($"登记表中 {module} 未填写中文名。");
    }

    var others = registry.Where(l => l.Contains($"| {number} |", StringComparison.Ordinal) && !l.StartsWith($"| {module} |", StringComparison.Ordinal));
    if (others.Any())
    {
        problems.Add($"编号 {number} 已被其他模块占用。");
    }

    if (Directory.Exists(Path.Combine(root, "src", "Modules", module)))
    {
        problems.Add($"src/Modules/{module} 已存在。");
    }

    return (problems, displayName);
}

static int Template(string root, string module, string displayName)
{
    var install = Run(root, "dotnet", "new install templates/kmic-module --force");
    return install != 0 ? install : Run(root, "dotnet", $"new kmic-module -n {module} -o . --force --displayName \"{displayName}\"");
}

static string[] ProjectsOf(string module) =>
[
    $"src/Modules/{module}/Kmic.{module}.Contracts/Kmic.{module}.Contracts.csproj",
    $"src/Modules/{module}/Kmic.{module}.Domain/Kmic.{module}.Domain.csproj",
    $"src/Modules/{module}/Kmic.{module}.Application/Kmic.{module}.Application.csproj",
    $"src/Modules/{module}/Kmic.{module}.Infrastructure/Kmic.{module}.Infrastructure.csproj",
    $"src/Modules/{module}/Kmic.{module}.Presentation/Kmic.{module}.Presentation.csproj",
    $"tests/Modules/{module}/Kmic.{module}.Domain.Tests/Kmic.{module}.Domain.Tests.csproj",
];

static int AddToSolution(string root, string module)
{
    var projects = string.Join(' ', ProjectsOf(module));
    return Run(root, "dotnet", $"sln Kmic.slnx add {projects}");
}

static int Register(string root, string module)
{
    // 宿主引用 Infrastructure 与 Presentation 项目，并在 Program.cs 中注册
    var api = Path.Combine(root, "src", "Hosts", "Kmic.Api", "Kmic.Api.csproj");
    InsertAfterLast(api, "<ProjectReference ", $"""
        <ProjectReference Include="../../Modules/{module}/Kmic.{module}.Infrastructure/Kmic.{module}.Infrastructure.csproj" />
        <ProjectReference Include="../../Modules/{module}/Kmic.{module}.Presentation/Kmic.{module}.Presentation.csproj" />
        """);

    // 架构测试显式引用各层项目，需同步加入新模块的五个分层
    var architecture = Path.Combine(root, "tests", "Kmic.ArchitectureTests", "Kmic.ArchitectureTests.csproj");
    var layers = new[] { "Domain", "Contracts", "Application", "Infrastructure", "Presentation" };
    InsertAfterLast(architecture, "<ProjectReference ", string.Join(Environment.NewLine, layers.Select(l =>
        $"""    <ProjectReference Include="../../src/Modules/{module}/Kmic.{module}.{l}/Kmic.{module}.{l}.csproj" />""")));

    var program = Path.Combine(root, "src", "Hosts", "Kmic.Api", "Program.cs");
    var text = File.ReadAllText(program);
    text = text.Replace("using Kmic.BuildingBlocks.Presentation.OpenApi;", $"using Kmic.BuildingBlocks.Presentation.OpenApi;{Environment.NewLine}using Kmic.{module}.Infrastructure;{Environment.NewLine}using Kmic.{module}.Presentation;", StringComparison.Ordinal);
    text = text.Replace("builder.AddKmicHost(host => host", $"builder.AddKmicHost(host => host{Environment.NewLine}    .AddModule<{module}Module, {module}Endpoints>()", StringComparison.Ordinal);
    File.WriteAllText(program, text);

    // 在迁移程序中注册模块并添加项目引用
    var directory = Path.Combine(root, "src", "Hosts", MigrationRunner);
    InsertAfterLast(Path.Combine(directory, $"{MigrationRunner}.csproj"), "<ProjectReference ", $"""<ProjectReference Include="../../Modules/{module}/Kmic.{module}.Infrastructure/Kmic.{module}.Infrastructure.csproj" />""");
    var toolProgram = Path.Combine(directory, "Program.cs");
    var toolText = File.ReadAllText(toolProgram);
    toolText = toolText.Replace("using Microsoft.Extensions.Hosting;", $"using Kmic.{module}.Infrastructure;{Environment.NewLine}using Microsoft.Extensions.Hosting;", StringComparison.Ordinal);
    toolText = toolText.Replace("var modules = new ToolModules()", $"var modules = new ToolModules(){Environment.NewLine}    .Add<{module}Module>()", StringComparison.Ordinal);
    File.WriteAllText(toolProgram, toolText);

    return Run(root, "dotnet", "restore Kmic.slnx --force-evaluate");
}

// 在最后一个匹配 marker 的行之后插入新行，并保持相同缩进
static void InsertAfterLast(string file, string marker, string newLines)
{
    var lines = File.ReadAllLines(file).ToList();
    var index = lines.FindLastIndex(l => l.Contains(marker, StringComparison.Ordinal));
    var indent = new string(' ', lines[index].Length - lines[index].TrimStart().Length);
    lines.InsertRange(index + 1, newLines.Split('\n', StringSplitOptions.TrimEntries).Select(l => indent + l.Trim()));
    File.WriteAllLines(file, lines);
}

// dotnet ef 需要指定可执行的启动项目，此处使用 Kmic.Api
// 初始迁移生成后，在 Up 方法开头注入模块 schema 创建与运行角色授权
static int Migration(string root, string module)
{
    var arguments = $"ef migrations add InitializeModuleSchema --project src/Modules/{module}/Kmic.{module}.Infrastructure --startup-project src/Hosts/Kmic.Api --context {module}DbContext --output-dir Persistence/Migrations";
    var exitCode = Run(root, "dotnet", arguments);
    if (exitCode != 0)
    {
        return exitCode;
    }

    var directory = Path.Combine(root, "src", "Modules", module, $"Kmic.{module}.Infrastructure", "Persistence", "Migrations");
    var migration = Directory.GetFiles(directory, "*_InitializeModuleSchema.cs").Single(f => !f.EndsWith(".Designer.cs", StringComparison.Ordinal));
    var text = File.ReadAllText(migration);
    text = text.Replace("using System;", $"using System;{Environment.NewLine}using Kmic.BuildingBlocks.Infrastructure.Persistence;", StringComparison.Ordinal);
    text = Regex.Replace(text, @"(?<head>protected override void Up\(MigrationBuilder migrationBuilder\)\s*\{)", $"${{head}}{Environment.NewLine}            migrationBuilder.InitializeModuleSchema(\"{module}\");{Environment.NewLine}", RegexOptions.CultureInvariant, TimeSpan.FromSeconds(1));
    File.WriteAllText(migration, text);
    return Run(root, "dotnet", "build Kmic.slnx --nologo");
}

// dotnet CLI 生成的文件默认带 CRLF（迁移文件还含 UTF-8 BOM），此处统一转为 UTF-8 无 BOM 与 LF
// 前一步 restore --force-evaluate 会以 CRLF 重写所有 packages.lock.json，一并规整以避免 git status 误报变更
static int Normalize(string root, string module)
{
    var files = Directory.GetFiles(Path.Combine(root, "src", "Modules", module), "*", SearchOption.AllDirectories)
        .Concat(Directory.GetFiles(Path.Combine(root, "tests", "Modules", module), "*", SearchOption.AllDirectories))
        .Concat(Directory.GetFiles(Path.Combine(root, "src"), "packages.lock.json", SearchOption.AllDirectories))
        .Concat(Directory.GetFiles(Path.Combine(root, "tests"), "packages.lock.json", SearchOption.AllDirectories))
        .Concat([
            Path.Combine(root, "Kmic.slnx"),
            Path.Combine(root, $"{module}.slnf"),
            Path.Combine(root, "src", "Hosts", "Kmic.Api", "Kmic.Api.csproj"),
            Path.Combine(root, "src", "Hosts", "Kmic.Api", "Program.cs"),
            Path.Combine(root, "src", "Hosts", "Kmic.MigrationRunner", "Kmic.MigrationRunner.csproj"),
            Path.Combine(root, "src", "Hosts", "Kmic.MigrationRunner", "Program.cs"),
            Path.Combine(root, "tests", "Kmic.ArchitectureTests", "Kmic.ArchitectureTests.csproj"),
        ])
        .Where(f => !f.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}", StringComparison.Ordinal)
            && !f.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}", StringComparison.Ordinal)
            && File.Exists(f));
    foreach (var file in files)
    {
        var text = File.ReadAllText(file).Replace("\r\n", "\n", StringComparison.Ordinal);
        File.WriteAllText(file, text, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
    }

    return Run(root, "dotnet", "format Kmic.slnx");
}

static int Run(string root, string fileName, string arguments)
{
    var startInfo = new ProcessStartInfo(fileName, arguments) { WorkingDirectory = root, UseShellExecute = false };
    using var process = Process.Start(startInfo) ?? throw new InvalidOperationException($"无法启动 {fileName}。");
    process.WaitForExit();
    return process.ExitCode;
}
