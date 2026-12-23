using VortexLauncher.Core.Models;

namespace VortexLauncher.Core.Services;

public static class EnvironmentScanner
{
    public static string? FindLocalPgBin()
    {
        var userProfile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        var candidates = new[]
        {
            Path.Combine(userProfile, "Tools", "pgsql17", "bin"),
            @"C:\Program Files\PostgreSQL\17\bin"
        };

        foreach (var dir in candidates)
        {
            if (File.Exists(Path.Combine(dir, "pg_ctl.exe")))
                return dir;
        }

        var pgCtl = ProcessRunnerService.FindExecutableOnPath("pg_ctl");
        return pgCtl is not null ? Path.GetDirectoryName(pgCtl) : null;
    }

    public static string GetLocalPgDataDir()
    {
        var userProfile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        var portable = Path.Combine(userProfile, "Tools", "pgsql17", "data");
        if (File.Exists(Path.Combine(portable, "PG_VERSION")))
            return portable;

        var programData = @"C:\Program Files\PostgreSQL\17\data";
        if (File.Exists(Path.Combine(programData, "PG_VERSION")))
            return programData;

        return portable;
    }

    public static async Task<IReadOnlyList<ToolStatus>> ScanToolsAsync(string repoRoot, string? webView2Version = null)
    {
        var tools = new List<ToolStatus>();

        var wingetOk = ProcessRunnerService.FindExecutableOnPath("winget") is not null;
        tools.Add(new("winget", "winget (Gestor Windows)", "winget (Windows Package Manager)", wingetOk, false, wingetOk,
            wingetOk ? "Disponible" : "No detectado (instala App Installer)", wingetOk ? "Available" : "Not found (install App Installer)"));

        var wvOk = !string.IsNullOrWhiteSpace(webView2Version);
        tools.Add(new("webview2", "Edge WebView2 Runtime", "Edge WebView2 Runtime", wvOk, true, wvOk,
            wvOk ? $"v{webView2Version}" : "No detectado", wvOk ? $"v{webView2Version}" : "Not found"));

        var dotnetTask = InspectDotnetAsync();
        var nodeTask = InspectNodeAsync();
        var dockerTask = InspectDockerAsync();
        var pgPortTask = PortInspector.IsTcpPortOpenAsync(5432);
        var pyTask = InspectPythonAsync();
        var ollamaPortTask = PortInspector.IsTcpPortOpenAsync(11434);

        await Task.WhenAll(dotnetTask, nodeTask, dockerTask, pgPortTask, pyTask, ollamaPortTask).ConfigureAwait(false);

        tools.Add(await dotnetTask.ConfigureAwait(false));
        tools.Add(await nodeTask.ConfigureAwait(false));
        tools.Add(await dockerTask.ConfigureAwait(false));

        var pgBin = FindLocalPgBin();
        var pgOpen = await pgPortTask.ConfigureAwait(false);
        var pgInstalled = pgBin is not null || pgOpen;
        tools.Add(new("pg17", "PostgreSQL 17", "PostgreSQL 17", pgInstalled, false, pgOpen,
            pgOpen ? "Activo en :5432" : pgBin is not null ? $"Local listo ({pgBin})" : "No instalado (usa Docker o InMemory)",
            pgOpen ? "Running on :5432" : pgBin is not null ? $"Local ready ({pgBin})" : "Not installed (use Docker or InMemory)",
            "PostgreSQL.PostgreSQL.17"));

        tools.Add(await pyTask.ConfigureAwait(false));

        var ollamaCmd = ProcessRunnerService.FindExecutableOnPath("ollama") is not null;
        var ollamaOpen = await ollamaPortTask.ConfigureAwait(false);
        tools.Add(new("ollama", "Ollama (IA local)", "Ollama (Local AI)", ollamaCmd || ollamaOpen, false, ollamaOpen,
            ollamaOpen ? "Activo en :11434" : ollamaCmd ? "Instalado (servicio apagado)" : "No instalado",
            ollamaOpen ? "Running on :11434" : ollamaCmd ? "Installed (service stopped)" : "Not installed",
            "Ollama.Ollama"));

        var envExists = !string.IsNullOrWhiteSpace(repoRoot) && File.Exists(Path.Combine(repoRoot, ".env"));
        tools.Add(new("env", "Archivo .env", ".env Configuration", envExists, true, envExists,
            envExists ? "Configurado" : "Falta (.env se genera en 1 clic)", envExists ? "Configured" : "Missing (auto-generated in 1 click)"));

        var nodeModules = !string.IsNullOrWhiteSpace(repoRoot) && Directory.Exists(Path.Combine(repoRoot, "frontend", "node_modules"));
        tools.Add(new("node_modules", "Dependencias Frontend", "Frontend node_modules", nodeModules, true, nodeModules,
            nodeModules ? "Instaladas" : "Ejecutar Reparar / Preparar", nodeModules ? "Installed" : "Run Repair / Prepare"));

        var apiDll = !string.IsNullOrWhiteSpace(repoRoot) && File.Exists(Path.Combine(repoRoot, "src", "Vortex.Api", "bin", "Debug", "net8.0", "Vortex.Api.dll"));
        tools.Add(new("api_dll", "Compilación Vortex.Api", "Vortex.Api Build", apiDll, false, apiDll,
            apiDll ? "Compilado (Debug)" : "Pendiente compilar (se compila al iniciar)",
            apiDll ? "Built (Debug)" : "Not built yet (built on launch)"));

        return tools;
    }

    public static async Task<GitInfo> InspectGitAsync(string repoRoot)
    {
        if (string.IsNullOrWhiteSpace(repoRoot) || !Directory.Exists(Path.Combine(repoRoot, ".git")))
            return new GitInfo(false, "—", "—", 0, "—", "—");

        var branch = await ProcessRunnerService.RunAsync("git", ["rev-parse", "--abbrev-ref", "HEAD"], repoRoot, timeoutSeconds: 5).ConfigureAwait(false);
        if (branch.ExitCode != 0)
            return new GitInfo(false, "—", "—", 0, "—", "—");

        var log = await ProcessRunnerService.RunAsync("git", ["log", "-1", "--pretty=format:%h|%cs|%s"], repoRoot, timeoutSeconds: 5).ConfigureAwait(false);
        var status = await ProcessRunnerService.RunAsync("git", ["status", "--porcelain"], repoRoot, timeoutSeconds: 6).ConfigureAwait(false);

        var logParts = log.StdOut.Trim().Split('|', 3);
        var commitShort = logParts.Length > 0 ? logParts[0] : "—";
        var commitDate = logParts.Length > 1 ? logParts[1] : "—";
        var commitMsg = logParts.Length > 2 ? logParts[2] : "—";
        var dirty = status.ExitCode == 0
            ? status.StdOut.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries).Length
            : 0;

        return new GitInfo(true, branch.StdOut.Trim(), commitShort, dirty, commitMsg, commitDate);
    }

    private static async Task<ToolStatus> InspectDotnetAsync()
    {
        if (ProcessRunnerService.FindExecutableOnPath("dotnet") is null)
            return new("dotnet8", ".NET 8 SDK", ".NET 8 SDK", false, true, false, "No instalado", "Not installed", "Microsoft.DotNet.SDK.8");

        var res = await ProcessRunnerService.RunAsync("dotnet", ["--list-sdks"], timeoutSeconds: 8).ConfigureAwait(false);
        var lines = res.StdOut.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries);
        var sdk8 = lines.FirstOrDefault(l => l.StartsWith("8.", StringComparison.Ordinal));
        if (sdk8 is not null)
        {
            var ver = sdk8.Split(' ')[0];
            return new("dotnet8", ".NET 8 SDK", ".NET 8 SDK", true, true, true, $"SDK {ver}", $"SDK {ver}", "Microsoft.DotNet.SDK.8");
        }
        return new("dotnet8", ".NET 8 SDK", ".NET 8 SDK", false, true, false, "Falta SDK 8.x", "Missing SDK 8.x", "Microsoft.DotNet.SDK.8");
    }

    private static async Task<ToolStatus> InspectNodeAsync()
    {
        var hasNode = ProcessRunnerService.FindExecutableOnPath("node") is not null;
        var hasNpm = ProcessRunnerService.FindExecutableOnPath("npm") is not null;
        if (!hasNode || !hasNpm)
            return new("nodejs", "Node.js / npm", "Node.js / npm", false, true, false, "No instalado", "Not installed", "OpenJS.NodeJS.LTS");

        var res = await ProcessRunnerService.RunAsync("node", ["-v"], timeoutSeconds: 5).ConfigureAwait(false);
        var ver = res.StdOut.Trim();
        return new("nodejs", "Node.js / npm", "Node.js / npm", true, true, true, ver, ver, "OpenJS.NodeJS.LTS");
    }

    private static async Task<ToolStatus> InspectDockerAsync()
    {
        if (ProcessRunnerService.FindExecutableOnPath("docker") is null)
            return new("docker", "Docker Desktop", "Docker Desktop", false, false, false, "No instalado", "Not installed", "Docker.DockerDesktop");

        var res = await ProcessRunnerService.RunAsync("docker", ["info"], timeoutSeconds: 6).ConfigureAwait(false);
        var running = res.ExitCode == 0;
        return new("docker", "Docker Desktop", "Docker Desktop", true, false, running,
            running ? "Instalado y activo" : "Instalado (daemon detenido)",
            running ? "Installed & running" : "Installed (daemon stopped)",
            "Docker.DockerDesktop");
    }

    private static async Task<ToolStatus> InspectPythonAsync()
    {
        if (ProcessRunnerService.FindExecutableOnPath("python") is null)
            return new("python", "Python 3", "Python 3", false, false, false, "No instalado", "Not installed", "Python.Python.3.12");

        var res = await ProcessRunnerService.RunAsync("python", ["--version"], timeoutSeconds: 5).ConfigureAwait(false);
        var ver = string.IsNullOrWhiteSpace(res.StdOut) ? res.StdErr.Trim() : res.StdOut.Trim();
        return new("python", "Python 3", "Python 3", true, false, true, ver, ver, "Python.Python.3.12");
    }
}
