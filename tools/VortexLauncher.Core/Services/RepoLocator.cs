namespace VortexLauncher.Core.Services;

public static class RepoLocator
{
    public static bool IsValidRepoRoot(string? path)
    {
        if (string.IsNullOrWhiteSpace(path) || !Directory.Exists(path))
            return false;

        return File.Exists(Path.Combine(path, "Vortex.sln"))
            && File.Exists(Path.Combine(path, ".env.example"))
            && Directory.Exists(Path.Combine(path, "frontend"))
            && File.Exists(Path.Combine(path, "src", "Vortex.Api", "Vortex.Api.csproj"));
    }

    public static string? FindRepoRoot(params string?[] startHints)
    {
        foreach (var hint in startHints)
        {
            if (string.IsNullOrWhiteSpace(hint)) continue;
            var current = TryGetFullPath(hint);
            for (var depth = 0; depth < 8 && current is not null; depth++)
            {
                if (IsValidRepoRoot(current))
                    return current;
                var parent = Directory.GetParent(current);
                current = parent?.FullName;
            }
        }
        return null;
    }

    private static string? TryGetFullPath(string path)
    {
        try
        {
            return Path.GetFullPath(path);
        }
        catch (Exception ex) when (ex is ArgumentException or NotSupportedException or PathTooLongException)
        {
            return null;
        }
    }
}
