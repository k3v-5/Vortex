using VortexLauncher.Core.Models;

namespace VortexLauncher.Core.Services;

public static class QuickSetupService
{
    public static IReadOnlyList<string> ComputeMissingPackages(
        string profile,
        IReadOnlyList<ToolStatus> tools,
        out bool pullOllamaModels,
        out string targetPreset)
    {
        var normalized = (profile ?? "quick-test").Trim().ToLowerInvariant();
        pullOllamaModels = normalized == "with-ollama";
        targetPreset = normalized == "docker-db" ? "docker-pg" : "inmemory";

        var neededKeys = new List<string> { "dotnet8", "nodejs" };
        if (normalized == "docker-db")
        {
            neededKeys.Add("docker");
        }
        else if (normalized == "with-ollama")
        {
            neededKeys.Add("ollama");
        }

        var missing = new List<string>();
        foreach (var key in neededKeys)
        {
            if (!tools.Any(t => string.Equals(t.Key, key, StringComparison.OrdinalIgnoreCase) && t.Installed))
            {
                missing.Add(key);
            }
        }
        return missing;
    }

    public static async Task<LauncherResult<string>> RunAsync(
        string repoRoot,
        string profile,
        string? seedPassword,
        bool autoOpenBrowser,
        RuntimeOrchestrator orchestrator,
        Action<string, string> emitLog,
        Action<string, int> emitStep)
    {
        if (!RepoLocator.IsValidRepoRoot(repoRoot))
        {
            return LauncherResult<string>.Fail("La carpeta seleccionada no es un repositorio Vortex válido.");
        }

        emitStep("deps", 10);
        var currentTools = await EnvironmentScanner.ScanToolsAsync(repoRoot).ConfigureAwait(false);
        var missing = ComputeMissingPackages(profile, currentTools, out var pullOllama, out var targetPreset);

        if (missing.Count > 0)
        {
            emitLog("info", $"[QuickSetup] Instalando dependencias faltantes: {string.Join(", ", missing)}...");
            var installRes = await orchestrator.InstallPackagesAsync(missing, pullOllamaModels: false).ConfigureAwait(false);
            if (!installRes.Success)
            {
                emitLog("warn", $"[QuickSetup] Aviso en instalación: {installRes.Message}");
            }
            ProcessRunnerService.RefreshPathFromSystem();
            emitLog("info", "[QuickSetup] PATH del sistema actualizado en vivo (sin reiniciar el launcher).");
        }

        if (pullOllama && ProcessRunnerService.FindExecutableOnPath("ollama") is not null)
        {
            foreach (var model in PackageCatalog.OllamaModels)
            {
                emitLog("info", $"[QuickSetup] Verificando modelo Ollama {model}...");
                await ProcessRunnerService.RunAsync("ollama", ["pull", model],
                    onLine: line => emitLog("info", $"  {line}"), timeoutSeconds: 900).ConfigureAwait(false);
            }
        }

        emitStep("env", 40);
        var envRes = EnvFileService.EnsureEnvFile(repoRoot, seedPassword);
        if (!envRes.Success)
        {
            return LauncherResult<string>.Fail(envRes.Message);
        }
        emitLog("ok", $"[QuickSetup] {envRes.Value!.MessageEs}");

        emitStep("restore", 60);
        var needsRestore = !File.Exists(Path.Combine(repoRoot, "src", "Vortex.Api", "obj", "project.assets.json"));
        var needsNpm = !Directory.Exists(Path.Combine(repoRoot, "frontend", "node_modules"));
        if (needsRestore || needsNpm)
        {
            var prepRes = await orchestrator.PrepareProjectAsync(repoRoot, seedPassword).ConfigureAwait(false);
            if (!prepRes.Success)
            {
                return LauncherResult<string>.Fail(prepRes.Message);
            }
        }
        else
        {
            emitLog("ok", "[QuickSetup] Paquetes .NET y node_modules ya listos.");
        }

        emitStep("start", 82);
        var startRes = await orchestrator.StartPresetAsync(
            repoRoot,
            targetPreset,
            ["core"],
            seedPassword,
            autoOpenBrowser).ConfigureAwait(false);

        if (!startRes.Success)
        {
            return LauncherResult<string>.Fail(startRes.Message);
        }

        emitStep("done", 100);
        return LauncherResult<string>.Ok($"Vortex ERP configurado e iniciado ({targetPreset}).");
    }
}
