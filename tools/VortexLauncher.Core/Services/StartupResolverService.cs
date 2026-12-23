namespace VortexLauncher.Core.Services;

public sealed record PresetResolution(
    string RequestedPreset,
    string EffectivePreset,
    bool UsedFallback,
    string? ReasonEs,
    string? ReasonEn
);

public static class StartupResolverService
{
    public const string DockerDesktopExePath = @"C:\Program Files\Docker\Docker\Docker Desktop.exe";

    public static string PickBestPreset(bool hasLocalPg, bool dockerInstalled, bool dockerRunning)
    {
        if (hasLocalPg) return "local-pg";
        if (dockerRunning) return "docker-pg";
        if (dockerInstalled) return "docker-pg";
        return "inmemory";
    }

    public static PresetResolution ResolvePreset(
        string requestedPreset,
        bool hasLocalPg,
        bool dockerInstalled,
        bool dockerRunning)
    {
        var req = string.IsNullOrWhiteSpace(requestedPreset) ? "local-pg" : requestedPreset.Trim().ToLowerInvariant();
        var needsDocker = req is "docker-pg" or "docker-full";
        var needsLocalPg = req == "local-pg";

        if (needsDocker && !dockerInstalled)
        {
            var fallback = hasLocalPg ? "local-pg" : "inmemory";
            var reasonEs = hasLocalPg
                ? "Docker Desktop no está instalado. Iniciando automáticamente en modo Entorno Local Persistente (PostgreSQL 17)."
                : "Docker Desktop ni PostgreSQL 17 están instalados. Iniciando automáticamente en modo Probar Ahora (InMemory).";
            var reasonEn = hasLocalPg
                ? "Docker Desktop is not installed. Automatically switching to Local Persistent DB (PostgreSQL 17)."
                : "Neither Docker Desktop nor PostgreSQL 17 is installed. Automatically switching to Quick Test (InMemory).";
            return new PresetResolution(req, fallback, true, reasonEs, reasonEn);
        }

        if (needsLocalPg && !hasLocalPg)
        {
            var fallback = dockerInstalled ? "docker-pg" : "inmemory";
            var reasonEs = dockerInstalled
                ? "PostgreSQL 17 local no está instalado. Iniciando automáticamente con Docker solo BD."
                : "PostgreSQL 17 local no está instalado. Iniciando automáticamente en modo Probar Ahora (InMemory).";
            var reasonEn = dockerInstalled
                ? "Local PostgreSQL 17 is not installed. Automatically switching to Docker DB Only."
                : "Local PostgreSQL 17 is not installed. Automatically switching to Quick Test (InMemory).";
            return new PresetResolution(req, fallback, true, reasonEs, reasonEn);
        }

        if (needsDocker && dockerInstalled && !dockerRunning)
        {
            return new PresetResolution(
                req,
                req,
                false,
                "Docker Desktop está instalado pero detenido; se intentará iniciar automáticamente.",
                "Docker Desktop is installed but stopped; attempting to start it automatically.");
        }

        return new PresetResolution(req, req, false, null, null);
    }

    public static string? FindDockerDesktopExe()
    {
        if (File.Exists(DockerDesktopExePath)) return DockerDesktopExePath;
        var localApp = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        var alt = Path.Combine(localApp, "Programs", "Docker", "Docker", "Docker Desktop.exe");
        return File.Exists(alt) ? alt : null;
    }
}
