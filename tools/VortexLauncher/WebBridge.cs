using System.Diagnostics;
using System.Reflection;
using System.Text.Json;
using VortexLauncher.Core.Models;
using VortexLauncher.Core.Services;

namespace VortexLauncher;

internal sealed class WebBridge
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private static readonly HashSet<string> AllowedUrls = new(StringComparer.OrdinalIgnoreCase)
    {
        "http://localhost:3000",
        "http://localhost:5175/scalar/v1",
        "http://localhost:5175/health",
        "http://localhost:11434"
    };

    private readonly SettingsStore _settingsStore;
    private readonly Action<string, object> _emitEvent;
    private readonly Func<string?, string?> _browseFolder;
    private readonly Action<string> _copyText;
    private readonly Action<string> _applyTheme;
    private string _repoRoot;
    private LauncherSettings _settings;

    public RuntimeOrchestrator Orchestrator { get; }

    public WebBridge(
        SettingsStore settingsStore,
        Action<string, object> emitEvent,
        Func<string?, string?> browseFolder,
        Action<string> copyText,
        Action<string> applyTheme)
    {
        _settingsStore = settingsStore;
        _emitEvent = emitEvent;
        _browseFolder = browseFolder;
        _copyText = copyText;
        _applyTheme = applyTheme;

        _settings = _settingsStore.Load();
        _repoRoot = RepoLocator.FindRepoRoot(_settings.LastRepoRoot, AppContext.BaseDirectory, Environment.CurrentDirectory)
            ?? _settings.LastRepoRoot
            ?? Environment.CurrentDirectory;

        Orchestrator = new RuntimeOrchestrator(
            (level, text) => _emitEvent("log", new { level, text, time = DateTime.Now.ToString("HH:mm:ss") }),
            state => _emitEvent("runtime", state));
    }

    public async Task<BridgeResponse> HandleAsync(string rawJson)
    {
        BridgeRequest? req;
        try
        {
            req = JsonSerializer.Deserialize<BridgeRequest>(rawJson, JsonOptions);
        }
        catch (JsonException)
        {
            return new BridgeResponse("invalid", false, null, "Solicitud JSON inválida.");
        }

        if (req is null || string.IsNullOrWhiteSpace(req.Id))
            return new BridgeResponse("invalid", false, null, "Solicitud vacía.");

        try
        {
            var data = await DispatchAsync(req.Action, req.Payload).ConfigureAwait(false);
            return new BridgeResponse(req.Id, true, data, null);
        }
        catch (Exception ex) when (ex is InvalidOperationException or ArgumentException or IOException)
        {
            return new BridgeResponse(req.Id, false, null, ex.Message);
        }
    }

    private async Task<object?> DispatchAsync(string action, JsonElement? payload)
    {
        switch (action)
        {
            case "snapshot":
                return await BuildSnapshotAsync().ConfigureAwait(false);

            case "healthTick":
                var rtTick = Orchestrator.GetState();
                var ports = await PortInspector.InspectTrackedPortsAsync(rtTick.DbPort).ConfigureAwait(false);
                return new { ports, runtime = rtTick };

            case "installPackages":
                var keys = ReadStringList(payload, "keys");
                var pullOllama = ReadBool(payload, "pullOllamaModels");
                var installRes = await Orchestrator.InstallPackagesAsync(keys, pullOllama).ConfigureAwait(false);
                if (!installRes.Success) throw new InvalidOperationException(installRes.Message);
                return await BuildSnapshotAsync().ConfigureAwait(false);

            case "prepareProject":
                var prepPw = ReadString(payload, "seedPassword");
                var prepRes = await Orchestrator.PrepareProjectAsync(_repoRoot, prepPw).ConfigureAwait(false);
                if (!prepRes.Success) throw new InvalidOperationException(prepRes.Message);
                return new { env = prepRes.Value, snapshot = await BuildSnapshotAsync().ConfigureAwait(false) };

            case "startPreset":
                var presetId = ReadString(payload, "presetId") ?? _settings.LastPreset;
                var profiles = ReadStringList(payload, "dockerProfiles");
                var startPw = ReadString(payload, "seedPassword");
                var autoOpen = payload.HasValue && payload.Value.TryGetProperty("autoOpenBrowser", out var ao)
                    ? ao.GetBoolean()
                    : _settings.AutoOpenBrowser;
                _settings = _settings with { LastPreset = presetId, AutoOpenBrowser = autoOpen };
                _settingsStore.Save(_settings);
                var startRes = await Orchestrator.StartPresetAsync(_repoRoot, presetId, profiles, startPw, autoOpen).ConfigureAwait(false);
                if (!startRes.Success) throw new InvalidOperationException(startRes.Message);
                return new { message = startRes.Value, snapshot = await BuildSnapshotAsync().ConfigureAwait(false) };

            case "startService":
            case "restartService":
                var svc = ReadString(payload, "service") ?? string.Empty;
                var forceMem = ReadBool(payload, "forceInMemory");
                var rebuild = ReadBool(payload, "rebuild");
                var svcRes = await Orchestrator.StartOrRestartServiceAsync(_repoRoot, svc, forceMem, rebuild).ConfigureAwait(false);
                if (!svcRes.Success) throw new InvalidOperationException(svcRes.Message);
                return new { message = svcRes.Value, snapshot = await BuildSnapshotAsync().ConfigureAwait(false) };

            case "stopService":
                var stopSvc = ReadString(payload, "service") ?? string.Empty;
                var stopSvcRes = Orchestrator.StopSingleService(stopSvc);
                if (!stopSvcRes.Success) throw new InvalidOperationException(stopSvcRes.Message);
                return new { message = stopSvcRes.Value, snapshot = await BuildSnapshotAsync().ConfigureAwait(false) };

            case "stopAll":
                var stopRes = await Orchestrator.StopAllAsync().ConfigureAwait(false);
                return new { message = stopRes.Value, snapshot = await BuildSnapshotAsync().ConfigureAwait(false) };

            case "repairEnv":
                var force = ReadBool(payload, "forceOverwrite");
                var reqPw = ReadString(payload, "seedPassword");
                var envRes = EnvFileService.EnsureEnvFile(_repoRoot, reqPw, force);
                if (!envRes.Success) throw new InvalidOperationException(envRes.Message);
                _emitEvent("log", new { level = "ok", text = envRes.Value!.MessageEs, time = DateTime.Now.ToString("HH:mm:ss") });
                return new { env = envRes.Value, snapshot = await BuildSnapshotAsync().ConfigureAwait(false) };

            case "generatePassword":
                return new { password = EnvFileService.GenerateSeedPassword() };

            case "freePort":
                var port = ReadInt(payload, "port");
                var freeRes = await PortInspector.FreePortAsync(port).ConfigureAwait(false);
                if (!freeRes.Success) throw new InvalidOperationException(freeRes.Message);
                _emitEvent("log", new { level = "ok", text = freeRes.Value!, time = DateTime.Now.ToString("HH:mm:ss") });
                return new { message = freeRes.Value, ports = await PortInspector.InspectTrackedPortsAsync(Orchestrator.GetState().DbPort).ConfigureAwait(false) };

            case "browseRepo":
                var selected = _browseFolder(_repoRoot);
                if (!string.IsNullOrWhiteSpace(selected))
                {
                    _repoRoot = selected;
                    _settings = _settings with { LastRepoRoot = selected };
                    _settingsStore.Save(_settings);
                }
                return await BuildSnapshotAsync().ConfigureAwait(false);

            case "quickSetup":
                var profile = ReadString(payload, "profile") ?? "quick-test";
                var qsPw = ReadString(payload, "seedPassword");
                var qsAutoOpen = payload.HasValue && payload.Value.TryGetProperty("autoOpenBrowser", out var qao)
                    ? qao.GetBoolean()
                    : _settings.AutoOpenBrowser;
                var qsRes = await QuickSetupService.RunAsync(
                    _repoRoot,
                    profile,
                    qsPw,
                    qsAutoOpen,
                    Orchestrator,
                    (lvl, txt) => _emitEvent("log", new { level = lvl, text = txt, time = DateTime.Now.ToString("HH:mm:ss") }),
                    (step, pct) => _emitEvent("quickSetupStep", new { step, pct })).ConfigureAwait(false);
                if (!qsRes.Success) throw new InvalidOperationException(qsRes.Message);
                _settings = _settings with { OnboardingDismissed = true, AutoOpenBrowser = qsAutoOpen };
                _settingsStore.Save(_settings);
                return new { message = qsRes.Value, snapshot = await BuildSnapshotAsync().ConfigureAwait(false) };

            case "saveSettings":
                var lang = ReadString(payload, "language") ?? _settings.Language;
                var theme = ReadString(payload, "theme") ?? _settings.Theme;
                var auto = payload.HasValue && payload.Value.TryGetProperty("autoOpenBrowser", out var ao2) ? ao2.GetBoolean() : _settings.AutoOpenBrowser;
                var pull = payload.HasValue && payload.Value.TryGetProperty("pullOllamaModels", out var po) ? po.GetBoolean() : _settings.PullOllamaModels;
                var dismissed = payload.HasValue && payload.Value.TryGetProperty("onboardingDismissed", out var od) ? od.GetBoolean() : _settings.OnboardingDismissed;
                var saveRes = _settingsStore.Save(_settings with { Language = lang, Theme = theme, AutoOpenBrowser = auto, PullOllamaModels = pull, OnboardingDismissed = dismissed });
                if (!saveRes.Success) throw new InvalidOperationException(saveRes.Message);
                _settings = saveRes.Value!;
                _applyTheme(_settings.Theme);
                return _settings;

            case "getDemoUsers":
                return PackageCatalog.DemoUsers;

            case "revealSeedPassword":
                return new { password = EnvFileService.ReadSeedPassword(_repoRoot) ?? string.Empty };

            case "copyText":
                var text = ReadString(payload, "text") ?? string.Empty;
                _copyText(text);
                return new { copied = true };

            case "openUrl":
                var url = ReadString(payload, "url") ?? string.Empty;
                if (!AllowedUrls.Contains(url)) throw new ArgumentException("URL no permitida.");
                Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
                return new { opened = true };

            case "openFolder":
                if (Directory.Exists(_repoRoot))
                    Process.Start(new ProcessStartInfo("explorer.exe", _repoRoot) { UseShellExecute = true });
                return new { opened = true };

            case "gitCheck":
                return await EnvironmentScanner.InspectGitAsync(_repoRoot).ConfigureAwait(false);

            default:
                throw new InvalidOperationException($"Acción desconocida: {action}");
        }
    }

    private async Task<LauncherSnapshot> BuildSnapshotAsync()
    {
        var wv = MainForm.GetInstalledWebView2Version();
        var rtNow = Orchestrator.GetState();
        var toolsTask = EnvironmentScanner.ScanToolsAsync(_repoRoot, wv);
        var portsTask = PortInspector.InspectTrackedPortsAsync(rtNow.DbPort);
        var gitTask = EnvironmentScanner.InspectGitAsync(_repoRoot);
        await Task.WhenAll(toolsTask, portsTask, gitTask).ConfigureAwait(false);

        var tools = await toolsTask.ConfigureAwait(false);
        var hasPg = tools.Any(t => t.Key == "pg17" && t.Installed);
        var dockerTool = tools.FirstOrDefault(t => t.Key == "docker");
        var dockerInstalled = dockerTool?.Installed == true;
        var dockerRunning = dockerTool?.Running == true;
        var resolution = StartupResolverService.ResolvePreset(_settings.LastPreset, hasPg, dockerInstalled, dockerRunning);
        var effectiveSettings = resolution.UsedFallback
            ? _settings with { LastPreset = StartupResolverService.PickBestPreset(hasPg, dockerInstalled, dockerRunning) }
            : _settings;

        var ver = Assembly.GetExecutingAssembly().GetName().Version?.ToString(3) ?? "1.0.0";
        var envExists = File.Exists(Path.Combine(_repoRoot, ".env"));
        var hasSeedPw = !string.IsNullOrWhiteSpace(EnvFileService.ReadSeedPassword(_repoRoot));

        return new LauncherSnapshot(
            RepoRoot: _repoRoot,
            RepoValid: RepoLocator.IsValidRepoRoot(_repoRoot),
            AppVersion: $"v{ver}",
            EnvExists: envExists,
            HasSeedPassword: hasSeedPw,
            Tools: tools,
            Ports: await portsTask.ConfigureAwait(false),
            Packages: PackageCatalog.Packages,
            Presets: PackageCatalog.Presets,
            Git: await gitTask.ConfigureAwait(false),
            Runtime: Orchestrator.GetState(),
            Settings: effectiveSettings
        );
    }

    private static string? ReadString(JsonElement? payload, string prop) =>
        payload.HasValue && payload.Value.TryGetProperty(prop, out var el) && el.ValueKind == JsonValueKind.String
            ? el.GetString()
            : null;

    private static bool ReadBool(JsonElement? payload, string prop) =>
        payload.HasValue && payload.Value.TryGetProperty(prop, out var el) && el.ValueKind == JsonValueKind.True;

    private static int ReadInt(JsonElement? payload, string prop) =>
        payload.HasValue && payload.Value.TryGetProperty(prop, out var el) && el.TryGetInt32(out var v) ? v : 0;

    private static List<string> ReadStringList(JsonElement? payload, string prop)
    {
        if (!payload.HasValue || !payload.Value.TryGetProperty(prop, out var el) || el.ValueKind != JsonValueKind.Array)
            return [];
        return el.EnumerateArray()
            .Where(item => item.ValueKind == JsonValueKind.String)
            .Select(item => item.GetString()!)
            .ToList();
    }
}
