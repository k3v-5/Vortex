namespace VortexLauncher.Core.Services;

public static class DockerCommandBuilder
{
    public static IReadOnlyList<string> BuildUpArgs(IEnumerable<string> profiles, bool buildImages = true)
    {
        var args = new List<string> { "compose" };
        foreach (var p in profiles.Where(p => !string.IsNullOrWhiteSpace(p)))
        {
            var normalized = p.Trim().ToLowerInvariant();
            if (PackageCatalog.AllowedDockerProfiles.Contains(normalized))
            {
                args.Add("--profile");
                args.Add(normalized);
            }
        }
        args.Add("up");
        args.Add("-d");
        if (buildImages)
        {
            args.Add("--build");
        }
        return args;
    }

    public static IReadOnlyList<string> BuildPostgresOnlyUpArgs() =>
        ["compose", "up", "-d", "postgres"];

    public static IReadOnlyList<string> BuildDownArgs() =>
        ["compose", "down"];
}
