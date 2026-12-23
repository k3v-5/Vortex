using System.Diagnostics;
using VortexLauncher.Core.Models;

namespace VortexLauncher.Core.Services;

public sealed class RuntimeOrchestrator
{
    private readonly object _sync = new();
    private readonly Action<string, string> _emitLog;
    private readonly Action<RuntimeStateDto> _emitState;
    private readonly Action<string> _openBrowser;
    private readonly ManagedProcessSlot _apiSlot;
    private readonly ManagedProcessSlot _feSlot;

    private bool _busy;
    private string? _activeTaskEs;
    private string? _activeTaskEn;
    private bool _localPgManaged;
    private bool _dockerManaged;
    private string? _activeMode;
    private string? _lastRepoRoot;
    private int _dbPort = 5432;

    public RuntimeOrchestrator(Action<string, string> emitLog, Action<RuntimeStateDto> emitState, Action<string>? openBrowser = null)
    {
        _emitLog = emitLog;
        _emitState = emitState;
        _openBrowser = openBrowser ?? (url => Process.Start(new ProcessStartInfo(url) { UseShellExecute = true }));
        _apiSlot = new ManagedProcessSlot("API", emitLog, EmitCurrentState);
        _feSlot = new ManagedProcessSlot("UI", emitLog, EmitCurrentState);
    }

    public RuntimeStateDto GetState()
    {
        lock (_sync)
        {
            return new RuntimeStateDto(
                _busy, _activeTaskEs, _activeTaskEn,
                _apiSlot.IsAlive, _apiSlot.Pid,
                _feSlot.IsAlive, _feSlot.Pid,
                _localPgManaged, _dockerManaged, _activeMode,
                _dbPort, _apiSlot.LastError, _feSlot.LastError);
        }
    }

    public async Task<LauncherResult<string>> InstallPackagesAsync(IReadOnlyList<string> keys, bool pullOllamaModels)
    {
        if (!TryEnterBusy("Instalando dependencias...", "Installing dependencies..."))
            return LauncherResult<string>.Fail("Ya hay una tarea en ejecución.");
        try
        {
            var allowedKeys = PackageCatalog.FilterAllowedKeys(keys);
            if (allowedKeys.Count == 0 && !pullOllamaModels) return LauncherResult<string>.Fail("Selecciona al menos una dependencia.");
            if (allowedKeys.Count > 0 && ProcessRunnerService.FindExecutableOnPath("winget") is null)
                return LauncherResult<string>.Fail("winget no está disponible. Instala App Installer desde Microsoft Store.");
            foreach (var key in allowedKeys)
            {
                var wingetId = PackageCatalog.ResolveWingetId(key)!;
                Log("info", $"Instalando {wingetId}...");
                var res = await ProcessRunnerService.RunAsync("winget",
                    ["install", "--id", wingetId, "--exact", "--accept-source-agreements", "--accept-package-agreements"],
                    onLine: line => Log("info", $"  {line}"), timeoutSeconds: 600).ConfigureAwait(false);
                if (res.ExitCode != 0) Log("warn", $"winget devolvió código {res.ExitCode} para {wingetId}.");
            }
            if (pullOllamaModels && ProcessRunnerService.FindExecutableOnPath("ollama") is not null)
            {
                foreach (var model in PackageCatalog.OllamaModels)
                {
                    Log("info", $"Descargando modelo Ollama {model}...");
                    await ProcessRunnerService.RunAsync("ollama", ["pull", model],
                        onLine: line => Log("info", $"  {line}"), timeoutSeconds: 900).ConfigureAwait(false);
                }
            }
            Log("ok", "Instalación finalizada. Reinicia el launcher si instalaste SDK/Node/Docker.");
            return LauncherResult<string>.Ok("Instalación completada.");
        }
        finally { ExitBusy(); }
    }

    public async Task<LauncherResult<EnvFileResult>> PrepareProjectAsync(string repoRoot, string? seedPassword = null)
    {
        if (!RepoLocator.IsValidRepoRoot(repoRoot)) return LauncherResult<EnvFileResult>.Fail("La carpeta seleccionada no es un repositorio Vortex válido.");
        if (!TryEnterBusy("Preparando proyecto (.env + restore + npm)...", "Preparing project (.env + restore + npm)..."))
            return LauncherResult<EnvFileResult>.Fail("Ya hay una tarea en ejecución.");
        try
        {
            var envRes = EnvFileService.EnsureEnvFile(repoRoot, seedPassword);
            if (!envRes.Success || envRes.Value is null) return LauncherResult<EnvFileResult>.Fail(envRes.Message);
            Log("ok", envRes.Value.MessageEs);
            await ProcessRunnerService.RunAsync("dotnet", ["restore", "Vortex.sln"], repoRoot, line => Log("info", $"  {line}"), timeoutSeconds: 300).ConfigureAwait(false);
            await ProcessRunnerService.RunAsync("cmd.exe", ["/c", "npm", "install"], Path.Combine(repoRoot, "frontend"), line => Log("info", $"  {line}"), timeoutSeconds: 300).ConfigureAwait(false);
            Log("ok", "Proyecto preparado y dependencias restauradas.");
            return LauncherResult<EnvFileResult>.Ok(envRes.Value);
        }
        finally { ExitBusy(); }
    }

    public async Task<LauncherResult<string>> StartPresetAsync(
        string repoRoot, string presetId, IReadOnlyList<string> dockerProfiles, string? seedPassword, bool autoOpenBrowser)
    {
        if (!RepoLocator.IsValidRepoRoot(repoRoot)) return LauncherResult<string>.Fail("La carpeta seleccionada no es un repositorio Vortex válido.");
        if (!TryEnterBusy("Preparando e iniciando Vortex ERP...", "Preparing and starting Vortex ERP..."))
            return LauncherResult<string>.Fail("Ya hay una tarea en ejecución.");
        try
        {
            _lastRepoRoot = repoRoot;
            var envEnsure = EnvFileService.EnsureEnvFile(repoRoot, seedPassword);
            if (!envEnsure.Success) return LauncherResult<string>.Fail(envEnsure.Message);
            if (envEnsure.Value?.Created == true) Log("ok", envEnsure.Value.MessageEs);

            var hasLocalPg = EnvironmentScanner.FindLocalPgBin() is not null || await PortInspector.IsTcpPortOpenAsync(5432).ConfigureAwait(false);
            var dockerInstalled = ProcessRunnerService.FindExecutableOnPath("docker") is not null;
            var dockerRunning = dockerInstalled && (await ProcessRunnerService.RunAsync("docker", ["info"], timeoutSeconds: 6).ConfigureAwait(false)).ExitCode == 0;
            var resolution = StartupResolverService.ResolvePreset(presetId, hasLocalPg, dockerInstalled, dockerRunning);
            var effective = resolution.EffectivePreset;
            if (resolution.UsedFallback && resolution.ReasonEs is not null) Log("warn", resolution.ReasonEs);

            if (effective is "docker-full" or "docker-pg" && !dockerRunning)
            {
                dockerRunning = await LocalServiceBootstrapper.EnsureDockerDaemonAsync(Log).ConfigureAwait(false);
                if (!dockerRunning) { effective = hasLocalPg ? "local-pg" : "inmemory"; Log("warn", $"Docker no está disponible; iniciando automáticamente en modo {effective}."); }
            }

            if (effective == "docker-full")
            {
                var args = DockerCommandBuilder.BuildUpArgs(dockerProfiles.Count > 0 ? dockerProfiles : ["core"], buildImages: true);
                Log("info", $"Ejecutando docker {string.Join(' ', args)}...");
                var res = await ProcessRunnerService.RunAsync("docker", args, repoRoot, line => Log("info", $"  {line}"), timeoutSeconds: 600).ConfigureAwait(false);
                if (res.ExitCode != 0) return LauncherResult<string>.Fail($"Docker Compose falló (código {res.ExitCode}): {res.StdErr.Trim()}");
                lock (_sync) { _dockerManaged = true; _activeMode = effective; }
                if (autoOpenBrowser) _openBrowser("http://localhost:3000");
                return LauncherResult<string>.Ok("Docker Compose activo.");
            }

            await LocalServiceBootstrapper.EnsureProjectDependenciesAsync(repoRoot, Log).ConfigureAwait(false);
            var (apiEnv, resolvedMode) = await PrepareDatabaseAndEnvAsync(repoRoot, effective).ConfigureAwait(false);
            effective = resolvedMode;
            lock (_sync) { _activeMode = effective; }

            var apiStarted = await LaunchApiAsync(repoRoot, apiEnv, rebuild: false).ConfigureAwait(false);
            LaunchFrontend(repoRoot);
            if (!apiStarted) return LauncherResult<string>.Fail(_apiSlot.LastError ?? "No se pudo compilar/iniciar Vortex.Api.");

            var (apiOk, feOk) = await WaitForPortsOrCrashAsync(waitApi: true, waitFe: true).ConfigureAwait(false);
            if (apiOk && feOk)
            {
                Log("ok", $"Vortex ERP listo ({effective}) en http://localhost:3000 (API: http://localhost:5175/scalar/v1).");
                if (autoOpenBrowser) _openBrowser("http://localhost:3000");
                return LauncherResult<string>.Ok($"Vortex ERP activo ({effective}).");
            }
            if (!apiOk)
            {
                var err = _apiSlot.LastError ?? "Vortex.Api no respondió en :5175. Revisa los logs o reintenta en modo InMemory.";
                return LauncherResult<string>.Fail(err);
            }
            return LauncherResult<string>.Ok($"API activa ({effective}); Frontend aún iniciando en :3000.");
        }
        finally { ExitBusy(); }
    }

    public async Task<LauncherResult<string>> StartOrRestartServiceAsync(string repoRoot, string service, bool forceInMemory = false, bool rebuild = false)
    {
        if (!RepoLocator.IsValidRepoRoot(repoRoot)) return LauncherResult<string>.Fail("Repositorio Vortex inválido.");
        if (!TryEnterBusy($"Reiniciando {service}...", $"Restarting {service}..."))
            return LauncherResult<string>.Fail("Ya hay una tarea en ejecución.");
        try
        {
            _lastRepoRoot = repoRoot;
            switch (service.ToLowerInvariant())
            {
                case "api":
                    var mode = forceInMemory ? "inmemory" : (_activeMode ?? "local-pg");
                    var (envVars, resolved) = await PrepareDatabaseAndEnvAsync(repoRoot, mode).ConfigureAwait(false);
                    lock (_sync) { _activeMode = resolved; }
                    if (!await LaunchApiAsync(repoRoot, envVars, rebuild).ConfigureAwait(false))
                        return LauncherResult<string>.Fail(_apiSlot.LastError ?? "No se pudo compilar/iniciar Vortex.Api.");
                    var (apiOk, _) = await WaitForPortsOrCrashAsync(waitApi: true, waitFe: false).ConfigureAwait(false);
                    return apiOk
                        ? LauncherResult<string>.Ok($"Backend Vortex.Api activo en :5175 ({resolved}).")
                        : LauncherResult<string>.Fail(_apiSlot.LastError ?? "Vortex.Api no respondió en :5175.");

                case "frontend":
                    LaunchFrontend(repoRoot);
                    var (_, feOk) = await WaitForPortsOrCrashAsync(waitApi: false, waitFe: true).ConfigureAwait(false);
                    return feOk
                        ? LauncherResult<string>.Ok("Frontend Vite activo en :3000.")
                        : LauncherResult<string>.Fail(_feSlot.LastError ?? "Frontend no respondió en :3000.");

                case "db":
                    var dotEnv = EnvFileService.ReadDotEnv(repoRoot);
                    dotEnv.TryGetValue("DATABASE_CONNECTION_STRING", out var cs);
                    var pg = await LocalServiceBootstrapper.EnsureLocalPostgresAsync(Log, cs).ConfigureAwait(false);
                    lock (_sync) { if (pg.StartedPortable) _localPgManaged = true; _dbPort = pg.Port; }
                    return pg.Ok
                        ? LauncherResult<string>.Ok($"PostgreSQL 17 activo en :{pg.Port}.")
                        : LauncherResult<string>.Fail(pg.ErrorMessage ?? "PostgreSQL no pudo iniciar.");

                default:
                    return LauncherResult<string>.Fail($"Servicio desconocido: {service}");
            }
        }
        finally { ExitBusy(); }
    }

    public LauncherResult<string> StopSingleService(string service)
    {
        if (service.Equals("api", StringComparison.OrdinalIgnoreCase))
        {
            var pid = _apiSlot.Stop();
            return LauncherResult<string>.Ok(pid.HasValue ? $"API detenida (PID {pid})." : "API no estaba gestionada por el launcher.");
        }
        if (service.Equals("frontend", StringComparison.OrdinalIgnoreCase))
        {
            var pid = _feSlot.Stop();
            return LauncherResult<string>.Ok(pid.HasValue ? $"Frontend detenido (PID {pid})." : "Frontend no estaba gestionado por el launcher.");
        }
        return LauncherResult<string>.Fail($"Servicio no soportado para parada individual: {service}");
    }

    public async Task<LauncherResult<string>> StopAllAsync()
    {
        bool stopPg; bool stopDocker; string? root;
        lock (_sync) { stopPg = _localPgManaged; stopDocker = _dockerManaged; root = _lastRepoRoot; _localPgManaged = false; _dockerManaged = false; _activeMode = null; _dbPort = 5432; }
        var stopped = new List<string>();
        if (_feSlot.Stop() is int fePid) stopped.Add($"Frontend PID {fePid}");
        if (_apiSlot.Stop() is int apiPid) stopped.Add($"API PID {apiPid}");
        if (stopPg)
        {
            var pgBin = EnvironmentScanner.FindLocalPgBin(); var pgData = EnvironmentScanner.GetLocalPgDataDir();
            if (pgBin is not null && File.Exists(Path.Combine(pgData, "PG_VERSION")))
            {
                await ProcessRunnerService.RunAsync(Path.Combine(pgBin, "pg_ctl.exe"), ["-D", pgData, "stop", "-m", "fast"], timeoutSeconds: 20).ConfigureAwait(false);
                stopped.Add("PostgreSQL 17 portátil");
            }
        }
        if (stopDocker && !string.IsNullOrWhiteSpace(root))
        {
            await ProcessRunnerService.RunAsync("docker", DockerCommandBuilder.BuildDownArgs(), root, timeoutSeconds: 60).ConfigureAwait(false);
            stopped.Add("Docker Compose");
        }
        var msg = stopped.Count > 0 ? $"Detenidos: {string.Join(", ", stopped)}." : "No había servicios iniciados por el launcher.";
        Log("info", msg); EmitCurrentState();
        return LauncherResult<string>.Ok(msg);
    }

    private async Task<(Dictionary<string, string> EnvVars, string ResolvedMode)> PrepareDatabaseAndEnvAsync(string repoRoot, string requestedMode)
    {
        var dotEnv = EnvFileService.ReadDotEnv(repoRoot);
        var envVars = BuildBaseApiEnv(dotEnv);
        await LocalServiceBootstrapper.ApplyOllamaEnvIfRunningAsync(envVars, Log).ConfigureAwait(false);
        var mode = requestedMode;

        if (mode == "docker-pg")
        {
            var res = await ProcessRunnerService.RunAsync("docker", DockerCommandBuilder.BuildPostgresOnlyUpArgs(), repoRoot, line => Log("info", $"  {line}"), timeoutSeconds: 180).ConfigureAwait(false);
            if (res.ExitCode == 0)
            {
                lock (_sync) { _dockerManaged = true; _dbPort = 5432; }
                envVars["Database__Provider"] = "PostgreSQL"; envVars["Database__UseInMemoryDatabase"] = "false";
                if (dotEnv.TryGetValue("DATABASE_CONNECTION_STRING", out var cs)) envVars["Database__ConnectionString"] = cs;
                return (envVars, mode);
            }
            Log("warn", $"Docker postgres falló ({res.StdErr.Trim()}); intentando PostgreSQL local...");
            mode = "local-pg";
        }
        if (mode == "local-pg")
        {
            dotEnv.TryGetValue("DATABASE_CONNECTION_STRING", out var envCs);
            var pg = await LocalServiceBootstrapper.EnsureLocalPostgresAsync(Log, envCs).ConfigureAwait(false);
            if (pg.StartedPortable) lock (_sync) { _localPgManaged = true; }
            if (pg.Ok && pg.ConnectionString is not null)
            {
                lock (_sync) { _dbPort = pg.Port; }
                envVars["Database__Provider"] = "PostgreSQL"; envVars["Database__UseInMemoryDatabase"] = "false";
                envVars["Database__ConnectionString"] = pg.ConnectionString;
                return (envVars, mode);
            }
            Log("warn", $"{pg.ErrorMessage ?? "PostgreSQL 17 no disponible"}; cambiando automáticamente a InMemory.");
            mode = "inmemory";
        }
        envVars["Database__Provider"] = "InMemory"; envVars["Database__UseInMemoryDatabase"] = "true"; envVars["Database__AutoEnsureCreated"] = "false";
        Log("info", "Configurado en modo Test Rápido (InMemory).");
        return (envVars, "inmemory");
    }

    private async Task<bool> LaunchApiAsync(string repoRoot, Dictionary<string, string> envVars, bool rebuild)
    {
        var apiProj = Path.Combine(repoRoot, "src", "Vortex.Api", "Vortex.Api.csproj");
        var apiDll = Path.Combine(repoRoot, "src", "Vortex.Api", "bin", "Debug", "net8.0", "Vortex.Api.dll");
        if (rebuild || !File.Exists(apiDll))
        {
            Log("info", "Compilando Vortex.Api (dotnet build -m:1)...");
            var build = await ProcessRunnerService.RunAsync("dotnet", ["build", apiProj, "-m:1", "--no-restore"], repoRoot,
                line => Log("info", $"  {line}"), timeoutSeconds: 300).ConfigureAwait(false);
            if (build.ExitCode != 0)
            {
                _apiSlot.SetManualError($"Error compilando Vortex.Api (código {build.ExitCode}). Revisa los logs.");
                return false;
            }
        }
        var psi = new ProcessStartInfo("dotnet") { WorkingDirectory = repoRoot, UseShellExecute = false, RedirectStandardOutput = true, RedirectStandardError = true, CreateNoWindow = true };
        psi.ArgumentList.Add("run"); psi.ArgumentList.Add("--no-build"); psi.ArgumentList.Add("--project"); psi.ArgumentList.Add(apiProj); psi.ArgumentList.Add("--launch-profile"); psi.ArgumentList.Add("http");
        foreach (var (k, v) in envVars) psi.Environment[k] = v;
        _apiSlot.Start(psi);
        Log("info", $"Backend Vortex.Api iniciado (PID={_apiSlot.Pid}, --no-build).");
        return _apiSlot.Pid.HasValue;
    }

    private void LaunchFrontend(string repoRoot)
    {
        var psi = new ProcessStartInfo("cmd.exe") { WorkingDirectory = Path.Combine(repoRoot, "frontend"), UseShellExecute = false, RedirectStandardOutput = true, RedirectStandardError = true, CreateNoWindow = true };
        psi.ArgumentList.Add("/c"); psi.ArgumentList.Add("npm"); psi.ArgumentList.Add("run"); psi.ArgumentList.Add("dev");
        _feSlot.Start(psi);
        Log("info", $"Frontend Vite iniciado (PID={_feSlot.Pid}).");
    }

    private async Task<(bool ApiOk, bool FeOk)> WaitForPortsOrCrashAsync(bool waitApi, bool waitFe)
    {
        var apiOk = !waitApi; var feOk = !waitFe;
        for (var i = 0; i < 90; i++)
        {
            if (waitApi && !apiOk)
            {
                apiOk = await PortInspector.IsTcpPortOpenAsync(5175).ConfigureAwait(false);
                if (!apiOk && !_apiSlot.IsAlive) { Log("err", "Vortex.Api se cerró antes de abrir :5175."); break; }
            }
            if (waitFe && !feOk)
            {
                feOk = await PortInspector.IsTcpPortOpenAsync(3000).ConfigureAwait(false);
                if (!feOk && !_feSlot.IsAlive) { Log("err", "Frontend Vite se cerró antes de abrir :3000."); break; }
            }
            if (apiOk && feOk) break;
            if (i % 10 == 9) Log("info", $"... esperando puertos ({i + 1}s): API={(apiOk ? "OK" : "...")} | UI={(feOk ? "OK" : "...")}");
            await Task.Delay(1000).ConfigureAwait(false);
        }
        return (apiOk, feOk);
    }

    private static Dictionary<string, string> BuildBaseApiEnv(Dictionary<string, string> dotEnv)
    {
        var env = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["ASPNETCORE_ENVIRONMENT"] = "Development", ["Database__AutoEnsureCreated"] = "true",
            ["Database__SeedDemoData"] = "true", ["Seed__DemoData"] = "true",
            ["Pac__Provider"] = "Sandbox", ["Pac__Environment"] = "Sandbox"
        };
        if (dotEnv.TryGetValue("JWT_SIGNING_KEY", out var jwt) && !string.IsNullOrWhiteSpace(jwt)) env["Jwt__SigningKey"] = jwt;
        if (dotEnv.TryGetValue("SEED_DEFAULT_PASSWORD", out var pw) && !string.IsNullOrWhiteSpace(pw)) env["Seed__DefaultPassword"] = pw;
        return env;
    }

    private bool TryEnterBusy(string es, string en) { lock (_sync) { if (_busy) return false; _busy = true; _activeTaskEs = es; _activeTaskEn = en; } EmitCurrentState(); return true; }
    private void ExitBusy() { lock (_sync) { _busy = false; _activeTaskEs = null; _activeTaskEn = null; } EmitCurrentState(); }
    private void EmitCurrentState() => _emitState(GetState());
    private void Log(string level, string text) => _emitLog(level, text);
}
