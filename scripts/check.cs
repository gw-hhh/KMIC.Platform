#:property RestorePackagesWithLockFile=false

// 本地与 CI 共用的质量检查入口：dotnet run scripts/check.cs
// 按下方顺序依次执行，任一步失败即中止并返回该步骤退出码；数据库测试与密钥扫描依赖 Docker
// 可选参数（仅本地使用，CI 不传）：
//   --fix-only  仅自动修复编码与换行（去除 BOM、CRLF 转 LF）后退出
//   --fix       先自动修复编码与换行，再执行全部检查
//   --fast      按工作区变更增量检查：跳过未改动端，仅格式检查变更 .cs，跳过 .NET 测试、接口类型比对、依赖漏洞、前端构建与端到端及密钥扫描
// 本地依赖锁文件未变更时，依赖漏洞扫描 24 小时内仅执行一次；CI 环境每次都会扫描
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

var root = FindRepositoryRoot();
var fixOnly = args.Contains("--fix-only", StringComparer.Ordinal);
var fix = fixOnly || args.Contains("--fix", StringComparer.Ordinal);
var fast = args.Contains("--fast", StringComparer.Ordinal);

// 与 shell 一致：命令不存在时退出码为 127
const int CommandNotFound = 127;

if (fixOnly)
{
    return CheckEncoding(root, fix: true);
}

var changedFiles = fast ? ChangedFiles(root) : [];
var hasFrontendChanges = !fast || changedFiles.Length == 0 || changedFiles.Any(f => f.StartsWith("web/", StringComparison.OrdinalIgnoreCase));
var hasBackendChanges = !fast || changedFiles.Length == 0 || changedFiles.Any(IsBackendChange);
var needPnpmInstall = !fast
    || !Directory.Exists(Path.Combine(root, "web", "node_modules"))
    || changedFiles.Length == 0
    || changedFiles.Any(f => string.Equals(f, "web/package.json", StringComparison.OrdinalIgnoreCase)
        || string.Equals(f, "web/pnpm-lock.yaml", StringComparison.OrdinalIgnoreCase));

// Fast 为 true 时，--fast 模式下也会执行
var steps = new (string Name, bool Fast, Func<int> Run)[]
{
    ("编码与换行（UTF-8 无 BOM、LF）", true, () => CheckEncoding(root, fix)),
    ("临时标记检查（【引用）", true, () => CheckWording(root)),
    // 代码风格与分析器规则由编译期检查（EnforceCodeStyleInBuild、警告即错误），此处仅检查空白、文件末尾换行与 using 顺序
    ("格式（空白与 using 顺序）", true, () => CheckDotnetFormat(root, fast, hasBackendChanges, changedFiles)),
    ("编译（警告即错误）", true, () => CheckDotnetBuild(root, fast, hasBackendChanges)),
    ("测试", false, () => WhenProjectsExist(root, () => WithDocker(() => RunLogged(root, "dotnet", "test --solution Kmic.slnx --no-build", Path.Combine("artifacts", "check", "tests.log"))))),
    ("依赖漏洞（含传递依赖）", false, () => WhenProjectsExist(root, () => CheckVulnerabilities(root))),
    // pnpm 版本与 web/package.json 保持一致
    // 接口类型比对依赖后端测试导出的 OpenAPI 文档，须在后端测试后执行
    ("前端依赖（pnpm install --frozen-lockfile）", true, () => CheckWebInstall(root, fast, hasFrontendChanges, needPnpmInstall)),
    ("前端接口类型比对", false, () => RunWeb(root, "run generate:api -- --check")),
    ("前端类型检查", true, () => CheckWebStep(root, fast, hasFrontendChanges, "run typecheck")),
    ("前端代码及依赖边界检查", true, () => CheckWebStep(root, fast, hasFrontendChanges, "run lint")),
    ("前端格式（prettier --check）", true, () => CheckWebStep(root, fast, hasFrontendChanges, "run format:check")),
    ("前端测试", true, () => CheckWebStep(root, fast, hasFrontendChanges, "run test")),
    ("前端构建", false, () => RunWeb(root, "run build")),
    ("前端端到端（Playwright，假后端）", false, () => RunEndToEnd(root)),
    // 密钥扫描包含提交历史，CI 必须检出完整历史
    ("密钥扫描（Gitleaks）", false, () => WithDocker(() => Run(root, "docker", $"run --rm -v \"{root}:/repo\" ghcr.io/gitleaks/gitleaks:v8.30.1 git /repo --config /repo/.gitleaks.toml --redact --no-banner"))),
};

var total = Stopwatch.StartNew();
foreach (var (name, _, run) in steps.Where(s => !fast || s.Fast))
{
    Console.WriteLine($"== {name}");
    var step = Stopwatch.StartNew();
    var exitCode = run();
    Console.WriteLine($"   用时 {Seconds(step.Elapsed)} 秒");
    if (exitCode != 0)
    {
        Console.WriteLine($"== 失败：{name}（退出码 {exitCode}）");
        return exitCode;
    }
}

Console.WriteLine(fast
    ? $"== 快速检查通过（共 {Seconds(total.Elapsed)} 秒；提交前仍需运行完整检查）"
    : $"== 全部通过（共 {Seconds(total.Elapsed)} 秒）");
return 0;

static int Seconds(TimeSpan elapsed) => (int)Math.Round(elapsed.TotalSeconds);

static string FindRepositoryRoot()
{
    var directory = new DirectoryInfo(Environment.CurrentDirectory);
    while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "Kmic.slnx")))
    {
        directory = directory.Parent;
    }

    return directory?.FullName ?? throw new InvalidOperationException("找不到 Kmic.slnx，请在仓库目录下运行。");
}

static int RunWhenProjectsExist(string root, string fileName, string arguments) =>
    WhenProjectsExist(root, () => Run(root, fileName, arguments));

static int WhenProjectsExist(string root, Func<int> run)
{
    var solution = File.ReadAllText(Path.Combine(root, "Kmic.slnx"));
    if (!solution.Contains("<Project ", StringComparison.Ordinal))
    {
        Console.WriteLine("   解决方案中没有项目，跳过 .NET 检查");
        return 0;
    }

    return run();
}

// dotnet list package --vulnerable 检出漏洞时退出码仍为 0，须解析 JSON 输出判断；扫描本身报错也判为失败
// 本地依赖锁文件未变更且 24 小时内已通过扫描时跳过，CI 环境每次都会执行
static int CheckVulnerabilities(string root)
{
    var ci = string.Equals(Environment.GetEnvironmentVariable("CI"), "true", StringComparison.OrdinalIgnoreCase);
    var record = Path.Combine(root, "artifacts", "check", "vulnerability-scan.txt");
    var fingerprint = LockFilesFingerprint(root);
    if (!ci && LastPassedScan(record, fingerprint) is { } scannedAt && TimeProvider.System.GetUtcNow() - scannedAt < TimeSpan.FromHours(24))
    {
        Console.WriteLine($"   依赖锁文件自上次扫描（{scannedAt.ToLocalTime():yyyy-MM-dd HH:mm}）后没有变化，24 小时内不重复扫描");
        return 0;
    }

    var (exitCode, output) = Capture(root, "dotnet", "list Kmic.slnx package --vulnerable --include-transitive --format json");
    if (exitCode != 0)
    {
        Console.WriteLine(output);
        return exitCode;
    }

    using var report = JsonDocument.Parse(output);
    var problems = 0;
    foreach (var problem in Items(report.RootElement, "problems"))
    {
        Console.WriteLine($"   扫描出错：{problem}");
        problems++;
    }

    foreach (var project in Items(report.RootElement, "projects"))
    {
        var name = Path.GetFileNameWithoutExtension(project.GetProperty("path").GetString());
        foreach (var problem in Items(project, "problems"))
        {
            Console.WriteLine($"   {name} 扫描出错：{problem}");
            problems++;
        }

        var packages = Items(project, "frameworks").SelectMany(f => Items(f, "topLevelPackages").Concat(Items(f, "transitivePackages")));
        foreach (var package in packages)
        {
            foreach (var vulnerability in Items(package, "vulnerabilities"))
            {
                Console.WriteLine($"   {name}：{package.GetProperty("id").GetString()} {package.GetProperty("resolvedVersion").GetString()}，{vulnerability.GetProperty("severity").GetString()}，{vulnerability.GetProperty("advisoryurl").GetString()}");
                problems++;
            }
        }
    }

    if (problems > 0)
    {
        Console.WriteLine($"   发现 {problems} 处漏洞或扫描问题");
        return 1;
    }

    Directory.CreateDirectory(Path.GetDirectoryName(record)!);
    File.WriteAllLines(record, [fingerprint, TimeProvider.System.GetUtcNow().ToString("O", CultureInfo.InvariantCulture)]);
    Console.WriteLine("   没有已知漏洞");
    return 0;
}

// 返回上次扫描通过的时间；锁文件已变更或无记录时返回 null
static DateTimeOffset? LastPassedScan(string record, string fingerprint)
{
    if (!File.Exists(record))
    {
        return null;
    }

    var lines = File.ReadAllLines(record);
    return lines.Length == 2
        && string.Equals(lines[0], fingerprint, StringComparison.Ordinal)
        && DateTimeOffset.TryParse(lines[1], CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var scannedAt)
            ? scannedAt
            : null;
}

// 计算所有 packages.lock.json 路径与内容的 SHA-256 摘要，任意依赖版本变更均会触发更新
static string LockFilesFingerprint(string root)
{
    using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
    var lockFiles = ListFiles(root)
        .Where(f => string.Equals(Path.GetFileName(f), "packages.lock.json", StringComparison.Ordinal) && File.Exists(Path.Combine(root, f)))
        .Order(StringComparer.Ordinal);
    foreach (var file in lockFiles)
    {
        hash.AppendData(Encoding.UTF8.GetBytes(file + "\n"));
        hash.AppendData(File.ReadAllBytes(Path.Combine(root, file)));
    }

    return Convert.ToHexString(hash.GetHashAndReset());
}

static IEnumerable<JsonElement> Items(JsonElement element, string name) =>
    element.TryGetProperty(name, out var items) && items.ValueKind == JsonValueKind.Array ? items.EnumerateArray() : [];

static (int ExitCode, string Output) Capture(string root, string fileName, string arguments)
{
    var startInfo = new ProcessStartInfo(fileName, arguments)
    {
        WorkingDirectory = root,
        UseShellExecute = false,
        RedirectStandardOutput = true,
        StandardOutputEncoding = Encoding.UTF8,
    };
    using var process = Start(startInfo);
    if (process is null)
    {
        return (CommandNotFound, "");
    }

    var output = process.StandardOutput.ReadToEnd();
    process.WaitForExit();
    return (process.ExitCode, output);
}

static int RunWeb(string root, string pnpmArguments)
{
    if (!Directory.Exists(Path.Combine(root, "web")))
    {
        Console.WriteLine("   未找到 web 目录，跳过前端检查");
        return 0;
    }

    return Run(root, "npx", $"--yes pnpm@11.28.9 --dir web {pnpmArguments}");
}

// 浏览器安装于用户目录，已安装时几乎不耗时；CI 的 Linux 环境需一并安装系统依赖
static int RunEndToEnd(string root)
{
    var ci = string.Equals(Environment.GetEnvironmentVariable("CI"), "true", StringComparison.OrdinalIgnoreCase);
    var install = RunWeb(root, ci ? "exec playwright install --with-deps chromium" : "exec playwright install chromium");
    return install != 0 ? install : RunWeb(root, "run test:e2e");
}

static int Run(string root, string fileName, string arguments)
{
    // Windows 上的 npx 是批处理命令，需要通过 cmd.exe 执行
    var startInfo = OperatingSystem.IsWindows() && string.Equals(fileName, "npx", StringComparison.Ordinal)
        ? new ProcessStartInfo("cmd.exe", $"/c npx {arguments}")
        : new ProcessStartInfo(fileName, arguments);
    startInfo.WorkingDirectory = root;
    startInfo.UseShellExecute = false;
    using var process = Start(startInfo);
    if (process is null)
    {
        return CommandNotFound;
    }

    process.WaitForExit();
    return process.ExitCode;
}

// 同时输出到控制台并落盘到日志文件，便于事后排查偶发测试失败
static int RunLogged(string root, string fileName, string arguments, string logPath)
{
    var path = Path.Combine(root, logPath);
    Directory.CreateDirectory(Path.GetDirectoryName(path)!);
    using var log = new StreamWriter(path, append: false, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false)) { AutoFlush = true };
    var startInfo = new ProcessStartInfo(fileName, arguments)
    {
        WorkingDirectory = root,
        UseShellExecute = false,
        RedirectStandardOutput = true,
        RedirectStandardError = true,
        StandardOutputEncoding = Encoding.UTF8,
        StandardErrorEncoding = Encoding.UTF8,
    };
    using var process = Start(startInfo);
    if (process is null)
    {
        return CommandNotFound;
    }

    var gate = new Lock();
    void Write(string? line)
    {
        if (line is null)
        {
            return;
        }

        lock (gate)
        {
            Console.WriteLine(line);
            log.WriteLine(line);
        }
    }

    process.OutputDataReceived += (_, e) => Write(e.Data);
    process.ErrorDataReceived += (_, e) => Write(e.Data);
    process.BeginOutputReadLine();
    process.BeginErrorReadLine();
    process.WaitForExit();
    if (process.ExitCode != 0)
    {
        Console.WriteLine($"   完整日志已保存至 {logPath}");
    }

    return process.ExitCode;
}

// 命令不存在时提示并返回空，不抛出未处理的异常
static Process? Start(ProcessStartInfo startInfo)
{
    try
    {
        return Process.Start(startInfo) ?? throw new InvalidOperationException($"无法启动 {startInfo.FileName}。");
    }
    catch (Win32Exception)
    {
        Console.WriteLine($"   找不到命令 {startInfo.FileName}，请先安装并确认其已加入 PATH");
        return null;
    }
}

// 数据库测试（Testcontainers）与密钥扫描依赖 Docker，提前校验安装与运行状态，避免测试成片报连接失败
static int WithDocker(Func<int> run)
{
    var startInfo = new ProcessStartInfo("docker", "info --format {{.ServerVersion}}")
    {
        UseShellExecute = false,
        RedirectStandardOutput = true,
        RedirectStandardError = true,
    };
    using var process = Start(startInfo);
    if (process is null)
    {
        Console.WriteLine("   该步骤依赖 Docker：Windows 请安装 Docker Desktop，Linux 请安装 Docker Engine");
        return CommandNotFound;
    }

    process.StandardOutput.ReadToEnd();
    process.StandardError.ReadToEnd();
    process.WaitForExit();
    if (process.ExitCode != 0)
    {
        Console.WriteLine("   Docker 未运行，请先启动 Docker Desktop 或 Docker 服务后再试");
        return process.ExitCode;
    }

    return run();
}

static int CheckEncoding(string root, bool fix)
{
    var files = ListFiles(root);

    string[] binaryExtensions = [".png", ".jpg", ".jpeg", ".gif", ".webp", ".ico", ".pdf", ".xlsx", ".docx", ".zip", ".woff", ".woff2"];
    var problems = 0;
    var fixedFiles = 0;
    foreach (var file in files)
    {
        if (binaryExtensions.Contains(Path.GetExtension(file), StringComparer.OrdinalIgnoreCase))
        {
            continue;
        }

        // Windows 上的 NuGet 锁文件使用 CRLF，由 Git 入库时转为 LF
        if (string.Equals(Path.GetFileName(file), "packages.lock.json", StringComparison.OrdinalIgnoreCase))
        {
            continue;
        }

        var path = Path.Combine(root, file);
        if (!File.Exists(path))
        {
            continue;
        }

        var bytes = File.ReadAllBytes(path);
        var hasBom = bytes.AsSpan().StartsWith("﻿"u8);
        var hasCrlf = bytes.AsSpan().IndexOf("\r\n"u8) >= 0;
        if (!hasBom && !hasCrlf)
        {
            continue;
        }

        if (fix)
        {
            var text = Encoding.UTF8.GetString(hasBom ? bytes.AsSpan(3) : bytes);
            File.WriteAllText(path, text.Replace("\r\n", "\n", StringComparison.Ordinal), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
            Console.WriteLine($"   已修复：{file}");
            fixedFiles++;
            continue;
        }

        if (hasBom)
        {
            Console.WriteLine($"   含 UTF-8 BOM：{file}");
            problems++;
        }

        if (hasCrlf)
        {
            Console.WriteLine($"   换行应为 LF：{file}");
            problems++;
        }
    }

    Console.WriteLine(fix
        ? $"   已修复 {fixedFiles} 个文件"
        : $"   发现 {problems} 处编码或换行问题");
    return problems == 0 ? 0 : 1;
}

// 列出已跟踪文件和未被忽略的新文件，返回以 / 分隔的仓库相对路径
static string[] ListFiles(string root)
{
    var startInfo = new ProcessStartInfo("git", "-c core.quotepath=off ls-files -z --cached --others --exclude-standard")
    {
        WorkingDirectory = root,
        UseShellExecute = false,
        RedirectStandardOutput = true,
        StandardOutputEncoding = Encoding.UTF8,
    };
    using var git = Process.Start(startInfo) ?? throw new InvalidOperationException("无法启动 git。");
    var files = git.StandardOutput.ReadToEnd().Split('\0', StringSplitOptions.RemoveEmptyEntries);
    git.WaitForExit();
    return files;
}

// 仅拦截未清理的临时【引用】占位符，不对注释用词或设计文档引用做硬拦截
static int CheckWording(string root)
{
    string[] extensions = [".cs", ".ts", ".vue"];
    var problems = 0;
    foreach (var file in ListFiles(root))
    {
        // 本脚本包含规则字面量本身，予以豁免
        if (!extensions.Contains(Path.GetExtension(file), StringComparer.OrdinalIgnoreCase)
            || string.Equals(file, "scripts/check.cs", StringComparison.Ordinal))
        {
            continue;
        }

        var path = Path.Combine(root, file);
        if (!File.Exists(path))
        {
            continue;
        }

        var lines = File.ReadAllLines(path);
        for (var i = 0; i < lines.Length; i++)
        {
            if (lines[i].Contains("【引用", StringComparison.Ordinal))
            {
                Console.WriteLine($"   {file}:{i + 1} 禁止保留临时【引用】标记，请直接说明原因");
                problems++;
            }
        }
    }

    Console.WriteLine($"   发现 {problems} 处临时【引用】标记");
    return problems == 0 ? 0 : 1;
}

static bool IsBackendChange(string file) =>
    !file.StartsWith("web/", StringComparison.OrdinalIgnoreCase)
    && !file.StartsWith("docs/", StringComparison.OrdinalIgnoreCase)
    && !file.EndsWith(".md", StringComparison.OrdinalIgnoreCase);

static int CheckDotnetFormat(string root, bool fast, bool hasBackendChanges, string[] changedFiles)
{
    if (fast && !hasBackendChanges)
    {
        Console.WriteLine("   未改动后端文件，跳过");
        return 0;
    }

    if (!fast || changedFiles.Length == 0)
    {
        return RunWhenProjectsExist(root, "dotnet", "format Kmic.slnx --verify-no-changes --diagnostics IMPORTS");
    }

    bool touchesProjectOrRules = changedFiles.Any(f =>
        string.Equals(f, ".editorconfig", StringComparison.OrdinalIgnoreCase)
        || string.Equals(f, "Kmic.slnx", StringComparison.OrdinalIgnoreCase)
        || f.EndsWith(".csproj", StringComparison.OrdinalIgnoreCase)
        || f.EndsWith(".props", StringComparison.OrdinalIgnoreCase)
        || f.EndsWith(".targets", StringComparison.OrdinalIgnoreCase));
    if (touchesProjectOrRules)
    {
        return RunWhenProjectsExist(root, "dotnet", "format Kmic.slnx --verify-no-changes --diagnostics IMPORTS");
    }

    var changedCs = changedFiles
        .Where(f => f.EndsWith(".cs", StringComparison.OrdinalIgnoreCase)
            && !f.StartsWith("scripts/", StringComparison.OrdinalIgnoreCase)
            && File.Exists(Path.Combine(root, f)))
        .ToArray();
    if (changedCs.Length == 0)
    {
        Console.WriteLine("   没有变更的 .cs 文件，跳过格式检查");
        return 0;
    }

    var includes = string.Join(' ', changedCs.Select(f => $"\"{f}\""));
    return RunWhenProjectsExist(root, "dotnet", $"format Kmic.slnx --verify-no-changes --diagnostics IMPORTS --include {includes}");
}

static int CheckDotnetBuild(string root, bool fast, bool hasBackendChanges)
{
    if (fast && !hasBackendChanges)
    {
        Console.WriteLine("   未改动后端文件，跳过");
        return 0;
    }

    return RunWhenProjectsExist(root, "dotnet", "build Kmic.slnx --nologo");
}

static int CheckWebInstall(string root, bool fast, bool hasFrontendChanges, bool needPnpmInstall)
{
    if (fast && !hasFrontendChanges)
    {
        Console.WriteLine("   未改动前端文件，跳过");
        return 0;
    }

    if (fast && !needPnpmInstall)
    {
        Console.WriteLine("   前端依赖锁文件未变更，跳过安装");
        return 0;
    }

    return RunWeb(root, "install --frozen-lockfile");
}

static int CheckWebStep(string root, bool fast, bool hasFrontendChanges, string pnpmArguments)
{
    if (fast && !hasFrontendChanges)
    {
        Console.WriteLine("   未改动前端文件，跳过");
        return 0;
    }

    return RunWeb(root, pnpmArguments);
}

// 列出工作区已修改、已暂存或未跟踪的仓库相对路径，用于 --fast 增量跳过
static string[] ChangedFiles(string root)
{
    var startInfo = new ProcessStartInfo("git", "-c core.quotepath=off status --porcelain=v1 -z")
    {
        WorkingDirectory = root,
        UseShellExecute = false,
        RedirectStandardOutput = true,
        StandardOutputEncoding = Encoding.UTF8,
    };
    using var git = Process.Start(startInfo) ?? throw new InvalidOperationException("无法启动 git。");
    var entries = git.StandardOutput.ReadToEnd().Split('\0');
    git.WaitForExit();
    if (git.ExitCode != 0)
    {
        return [];
    }

    var paths = new List<string>();
    for (int i = 0; i < entries.Length; i++)
    {
        string entry = entries[i];
        if (entry.Length < 4)
        {
            continue;
        }

        string status = entry[..2];
        paths.Add(entry[3..]);
        if (status[0] is 'R' or 'C')
        {
            i++;
        }
    }

    return [.. paths];
}
