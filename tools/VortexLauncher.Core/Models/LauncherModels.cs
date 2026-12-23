namespace VortexLauncher.Core.Models;

public sealed record LauncherResult<T>(bool Success, T? Value, string Message)
{
    public static LauncherResult<T> Ok(T value, string message = "") => new(true, value, message);
    public static LauncherResult<T> Fail(string message) => new(false, default, message);
}

public sealed record PackageSpec(
    string Key,
    string LabelEs,
    string LabelEn,
    string WingetId,
    bool Required,
    string NoteEs,
    string NoteEn
);

public sealed record ToolStatus(
    string Key,
    string NameEs,
    string NameEn,
    bool Installed,
    bool Required,
    bool Running,
    string DetailEs,
    string DetailEn,
    string? WingetId = null
);

public sealed record PortStatus(
    int Port,
    string LabelEs,
    string LabelEn,
    bool InUse,
    int? Pid,
    string? ProcessName,
    bool IsHealthy,
    bool ExpectedByVortex
);

public sealed record GitInfo(
    bool Available,
    string Branch,
    string CommitShort,
    int DirtyCount,
    string LastCommitMessage,
    string LastCommitDate
);

public sealed record EnvFileResult(
    bool Created,
    string Path,
    string GeneratedSeedPassword,
    string MessageEs,
    string MessageEn
);

public sealed record DemoUserSpec(
    string Username,
    string Email,
    string RoleEs,
    string RoleEn,
    string ScopeEs,
    string ScopeEn
);

public sealed record PresetSpec(
    string Id,
    string TitleEs,
    string TitleEn,
    string DescEs,
    string DescEn,
    string BadgeEs,
    string BadgeEn,
    bool RequiresDocker,
    bool RequiresLocalPg
);

public sealed record RuntimeStateDto(
    bool Busy,
    string? ActiveTaskEs,
    string? ActiveTaskEn,
    bool ApiManaged,
    int? ApiPid,
    bool FrontendManaged,
    int? FrontendPid,
    bool LocalPgManaged,
    bool DockerManaged,
    string? ActiveMode,
    int DbPort = 5432,
    string? ApiError = null,
    string? FrontendError = null
);

public sealed record LauncherSettings(
    string Language = "es",
    string Theme = "dark",
    string? LastRepoRoot = null,
    string LastPreset = "local-pg",
    bool AutoOpenBrowser = true,
    bool PullOllamaModels = false,
    bool OnboardingDismissed = false
);

public sealed record LauncherSnapshot(
    string RepoRoot,
    bool RepoValid,
    string AppVersion,
    bool EnvExists,
    bool HasSeedPassword,
    IReadOnlyList<ToolStatus> Tools,
    IReadOnlyList<PortStatus> Ports,
    IReadOnlyList<PackageSpec> Packages,
    IReadOnlyList<PresetSpec> Presets,
    GitInfo Git,
    RuntimeStateDto Runtime,
    LauncherSettings Settings
);

public sealed record BridgeRequest(
    string Id,
    string Action,
    System.Text.Json.JsonElement? Payload
);

public sealed record BridgeResponse(
    string Id,
    bool Ok,
    object? Data,
    string? Error
);
