using System.Diagnostics;

namespace VortexLauncher.Core.Services;

public sealed record LocalPgBootstrapResult(
    bool Ok,
    bool StartedPortable,
    int Port,
    string? ConnectionString,
    string? ErrorMessage
);

public static class LocalServiceBootstrapper
{
    public static async Task<bool> EnsureDockerDaemonAsync(Action<string, string> log)
    {
        if (ProcessRunnerService.FindExecutableOnPath("docker") is null)
            return false;

        var info = await ProcessRunnerService.RunAsync("docker", ["info"], timeoutSeconds: 8).ConfigureAwait(false);
        if (info.ExitCode == 0) return true;

        var exe = StartupResolverService.FindDockerDesktopExe();
        if (exe is null)
        {
            log("warn", "Docker está en PATH pero Docker Desktop no responde y no se encontró su ejecutable.");
            return false;
        }

        log("info", "Iniciando Docker Desktop automáticamente (esperando daemon hasta 90s)...");
        try
        {
            Process.Start(new ProcessStartInfo(exe) { UseShellExecute = true });
        }
        catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or InvalidOperationException)
        {
            log("warn", $"No se pudo iniciar Docker Desktop: {ex.Message}");
            return false;
        }

        for (var i = 0; i < 45; i++)
        {
            await Task.Delay(2000).ConfigureAwait(false);
            var check = await ProcessRunnerService.RunAsync("docker", ["info"], timeoutSeconds: 6).ConfigureAwait(false);
            if (check.ExitCode == 0)
            {
                log("ok", "Docker Desktop activo y listo.");
                return true;
            }
            if (i % 5 == 4) log("info", $"... esperando Docker Desktop ({(i + 1) * 2}s)...");
        }

        log("warn", "Docker Desktop no respondió a tiempo.");
        return false;
    }

    public static string ExtractPasswordFromConnectionString(string? connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString)) return string.Empty;
        foreach (var segment in connectionString.Split(';', StringSplitOptions.RemoveEmptyEntries))
        {
            var idx = segment.IndexOf('=');
            if (idx <= 0) continue;
            var key = segment[..idx].Trim();
            if (key.Equals("Password", StringComparison.OrdinalIgnoreCase) || key.Equals("Pwd", StringComparison.OrdinalIgnoreCase))
            {
                return segment[(idx + 1)..].Trim();
            }
        }
        return string.Empty;
    }

    public static async Task<LocalPgBootstrapResult> EnsureLocalPostgresAsync(
        Action<string, string> log,
        string? envConnectionString = null,
        string pgUser = "vortex_user",
        string pgDb = "vortex_db",
        int preferredPortablePort = 5433)
    {
        var pgBin = EnvironmentScanner.FindLocalPgBin();
        var pgData = EnvironmentScanner.GetLocalPgDataDir();
        var psql = pgBin is not null ? Path.Combine(pgBin, "psql.exe") : ProcessRunnerService.FindExecutableOnPath("psql");
        var envPw = ExtractPasswordFromConnectionString(envConnectionString);

        // 1. If :5432 is already open, verify vortex_user actually authenticates (never hang without -w).
        if (await PortInspector.IsTcpPortOpenAsync(5432).ConfigureAwait(false) && psql is not null && File.Exists(psql))
        {
            if (!string.IsNullOrEmpty(envPw) && await CanConnectAsync(psql, 5432, pgUser, "postgres", envPw).ConfigureAwait(false))
            {
                await EnsureDatabaseAndVectorAsync(psql, 5432, pgUser, pgDb, envPw, log).ConfigureAwait(false);
                var cs = $"Host=127.0.0.1;Port=5432;Database={pgDb};Username={pgUser};Password={envPw};Include Error Detail=true;";
                log("ok", "PostgreSQL 17 en :5432 autenticado correctamente.");
                return new LocalPgBootstrapResult(true, false, 5432, cs, null);
            }

            if (await CanConnectAsync(psql, 5432, pgUser, "postgres", string.Empty).ConfigureAwait(false))
            {
                await EnsureDatabaseAndVectorAsync(psql, 5432, pgUser, pgDb, string.Empty, log).ConfigureAwait(false);
                var cs = $"Host=127.0.0.1;Port=5432;Database={pgDb};Username={pgUser};Password=;Include Error Detail=true;";
                log("ok", "PostgreSQL 17 local en :5432 (trust) listo.");
                return new LocalPgBootstrapResult(true, false, 5432, cs, null);
            }

            log("warn", "El puerto :5432 está ocupado por otro servicio PostgreSQL que rechazó a 'vortex_user'. Usando PostgreSQL 17 portátil de Vortex en un puerto libre...");
        }

        // 2. Start portable PostgreSQL 17 cluster on :5432 if free, otherwise first free port in 5433..5439.
        if (pgBin is null || !File.Exists(Path.Combine(pgData, "PG_VERSION")))
        {
            return new LocalPgBootstrapResult(false, false, 5432, null,
                "Puerto :5432 ocupado por otro PostgreSQL (rechazó 'vortex_user') y no se encontró el cluster portátil de Vortex.");
        }

        var port5432Free = !await PortInspector.IsTcpPortOpenAsync(5432).ConfigureAwait(false);
        var targetPort = port5432Free ? 5432 : await FindFreePortAsync(preferredPortablePort, 5439).ConfigureAwait(false);
        if (targetPort <= 0)
        {
            return new LocalPgBootstrapResult(false, false, 5432, null, "No se encontró un puerto libre entre 5433 y 5439 para PostgreSQL portátil.");
        }

        var pgCtl = Path.Combine(pgBin, "pg_ctl.exe");
        var status = await ProcessRunnerService.RunAsync(pgCtl, ["status", "-D", pgData], timeoutSeconds: 8).ConfigureAwait(false);
        var started = false;
        if (status.ExitCode == 0)
        {
            var runningPort = await DetectRunningPortablePortAsync(psql, pgUser, targetPort).ConfigureAwait(false);
            if (runningPort > 0) targetPort = runningPort;
        }
        else
        {
            var pgLog = Path.Combine(Path.GetDirectoryName(pgData) ?? pgData, "postgres.log");
            log("info", $"Iniciando PostgreSQL 17 portátil de Vortex en :{targetPort}...");
            var startRes = await ProcessRunnerService.RunAsync(pgCtl, ["-D", pgData, "-l", pgLog, "-o", $"-p {targetPort}", "start"], timeoutSeconds: 30).ConfigureAwait(false);
            if (startRes.ExitCode != 0)
            {
                return new LocalPgBootstrapResult(false, false, targetPort, null, $"pg_ctl falló en :{targetPort}: {startRes.StdErr.Trim()}");
            }
            started = true;

            var ready = false;
            for (var i = 0; i < 20; i++)
            {
                if (await PortInspector.IsTcpPortOpenAsync(targetPort).ConfigureAwait(false)) { ready = true; break; }
                await Task.Delay(1000).ConfigureAwait(false);
            }
            if (!ready)
            {
                return new LocalPgBootstrapResult(false, true, targetPort, null, $"PostgreSQL 17 portátil no respondió en :{targetPort}; revisa {pgLog}.");
            }
        }

        if (psql is not null && File.Exists(psql))
        {
            if (!await CanConnectAsync(psql, targetPort, pgUser, "postgres", string.Empty).ConfigureAwait(false))
            {
                return new LocalPgBootstrapResult(false, started, targetPort, null,
                    $"No se pudo autenticar 'vortex_user' en PostgreSQL portátil :{targetPort}.");
            }
            await EnsureDatabaseAndVectorAsync(psql, targetPort, pgUser, pgDb, string.Empty, log).ConfigureAwait(false);
        }

        var connStr = $"Host=127.0.0.1;Port={targetPort};Database={pgDb};Username={pgUser};Password=;Include Error Detail=true;";
        log("ok", $"PostgreSQL 17 portátil listo en :{targetPort} (sin conflicto con :5432).");
        return new LocalPgBootstrapResult(true, started, targetPort, connStr, null);
    }

    public static async Task EnsureProjectDependenciesAsync(string repoRoot, Action<string, string> log)
    {
        var assetsFile = Path.Combine(repoRoot, "src", "Vortex.Api", "obj", "project.assets.json");
        if (!File.Exists(assetsFile))
        {
            log("info", "Restaurando paquetes .NET automáticamente (primera vez)...");
            var restore = await ProcessRunnerService.RunAsync("dotnet", ["restore", "Vortex.sln"], repoRoot,
                line => log("info", $"  {line}"), timeoutSeconds: 300).ConfigureAwait(false);
            if (restore.ExitCode != 0)
                log("warn", $"dotnet restore devolvió código {restore.ExitCode}: {restore.StdErr.Trim()}");
        }

        var feDir = Path.Combine(repoRoot, "frontend");
        if (!Directory.Exists(Path.Combine(feDir, "node_modules")))
        {
            log("info", "Instalando dependencias de frontend (npm install)...");
            var npm = await ProcessRunnerService.RunAsync("cmd.exe", ["/c", "npm", "install"], feDir,
                line => log("info", $"  {line}"), timeoutSeconds: 300).ConfigureAwait(false);
            if (npm.ExitCode != 0)
                log("warn", $"npm install devolvió código {npm.ExitCode}: {npm.StdErr.Trim()}");
        }
    }

    public static async Task ApplyOllamaEnvIfRunningAsync(Dictionary<string, string> envVars, Action<string, string> log)
    {
        if (!await PortInspector.IsTcpPortOpenAsync(11434).ConfigureAwait(false)) return;
        envVars["Embeddings__Provider"] = "OLLAMA";
        envVars["Embeddings__ModelName"] = "nomic-embed-text";
        envVars["Embeddings__EndpointUrl"] = "http://127.0.0.1:11434/api/embed";
        envVars["Embeddings__Dimensions"] = "768";
        envVars["Embeddings__UseTaskPrefixes"] = "true";
        envVars["Copilot__LocalEndpointUrl"] = "http://127.0.0.1:11434/v1/chat/completions";
        envVars["Copilot__LocalModelName"] = "qwen2.5:3b";
        envVars["Copilot__TimeoutSeconds"] = "15";
        log("info", "Ollama detectado en :11434; copiloto IA local conectado automáticamente.");
    }

    private static async Task<bool> CanConnectAsync(string psql, int port, string user, string db, string password)
    {
        var env = string.IsNullOrEmpty(password) ? null : new Dictionary<string, string> { ["PGPASSWORD"] = password };
        var res = await ProcessRunnerService.RunAsync(
            psql, ["-w", "-h", "127.0.0.1", "-p", port.ToString(), "-U", user, "-d", db, "-tAc", "SELECT 1;"],
            timeoutSeconds: 6, environment: env).ConfigureAwait(false);
        return res.ExitCode == 0 && res.StdOut.Trim() == "1";
    }

    private static async Task EnsureDatabaseAndVectorAsync(string psql, int port, string user, string db, string password, Action<string, string> log)
    {
        var env = string.IsNullOrEmpty(password) ? null : new Dictionary<string, string> { ["PGPASSWORD"] = password };
        var exists = await ProcessRunnerService.RunAsync(
            psql, ["-w", "-h", "127.0.0.1", "-p", port.ToString(), "-U", user, "-d", "postgres", "-tAc", $"SELECT 1 FROM pg_database WHERE datname = '{db}';"],
            timeoutSeconds: 6, environment: env).ConfigureAwait(false);
        if (exists.ExitCode == 0 && exists.StdOut.Trim() != "1")
        {
            log("info", $"Creando base de datos '{db}' en :{port}...");
            await ProcessRunnerService.RunAsync(
                psql, ["-w", "-h", "127.0.0.1", "-p", port.ToString(), "-U", user, "-d", "postgres", "-c", $"CREATE DATABASE \"{db}\" OWNER \"{user}\";"],
                timeoutSeconds: 10, environment: env).ConfigureAwait(false);
        }

        await ProcessRunnerService.RunAsync(
            psql, ["-w", "-h", "127.0.0.1", "-p", port.ToString(), "-U", user, "-d", db, "-c", "CREATE EXTENSION IF NOT EXISTS vector;"],
            timeoutSeconds: 8, environment: env).ConfigureAwait(false);
    }

    private static async Task<int> FindFreePortAsync(int start, int end)
    {
        for (var p = start; p <= end; p++)
        {
            if (!await PortInspector.IsTcpPortOpenAsync(p).ConfigureAwait(false)) return p;
        }
        return -1;
    }

    private static async Task<int> DetectRunningPortablePortAsync(string? psql, string user, int fallback)
    {
        if (psql is null || !File.Exists(psql)) return fallback;
        for (var p = 5433; p <= 5439; p++)
        {
            if (await PortInspector.IsTcpPortOpenAsync(p).ConfigureAwait(false) && await CanConnectAsync(psql, p, user, "postgres", string.Empty).ConfigureAwait(false))
                return p;
        }
        return fallback;
    }
}
