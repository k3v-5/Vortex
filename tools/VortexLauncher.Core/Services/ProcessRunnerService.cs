using System.Diagnostics;
using System.Text;

namespace VortexLauncher.Core.Services;

public sealed record CommandOutput(int ExitCode, string StdOut, string StdErr);

public static class ProcessRunnerService
{
    public static async Task<CommandOutput> RunAsync(
        string fileName,
        IReadOnlyList<string> args,
        string? workingDirectory = null,
        Action<string>? onLine = null,
        int timeoutSeconds = 60,
        CancellationToken cancellationToken = default,
        IReadOnlyDictionary<string, string>? environment = null)
    {
        var psi = new ProcessStartInfo
        {
            FileName = fileName,
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true,
            StandardOutputEncoding = Encoding.UTF8,
            StandardErrorEncoding = Encoding.UTF8
        };

        if (environment is not null)
        {
            foreach (var (key, value) in environment)
            {
                psi.Environment[key] = value;
            }
        }

        if (!string.IsNullOrWhiteSpace(workingDirectory) && Directory.Exists(workingDirectory))
        {
            psi.WorkingDirectory = workingDirectory;
        }

        foreach (var arg in args)
        {
            psi.ArgumentList.Add(arg);
        }

        var stdout = new StringBuilder();
        var stderr = new StringBuilder();

        using var process = new Process { StartInfo = psi, EnableRaisingEvents = true };
        process.OutputDataReceived += (_, e) =>
        {
            if (e.Data is null) return;
            lock (stdout) { stdout.AppendLine(e.Data); }
            onLine?.Invoke(e.Data);
        };
        process.ErrorDataReceived += (_, e) =>
        {
            if (e.Data is null) return;
            lock (stderr) { stderr.AppendLine(e.Data); }
            onLine?.Invoke(e.Data);
        };

        try
        {
            if (!process.Start())
            {
                return new CommandOutput(-1, string.Empty, $"Failed to start {fileName}");
            }
        }
        catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or InvalidOperationException)
        {
            return new CommandOutput(-1, string.Empty, ex.Message);
        }

        process.BeginOutputReadLine();
        process.BeginErrorReadLine();

        using var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        if (timeoutSeconds > 0)
        {
            cts.CancelAfter(TimeSpan.FromSeconds(timeoutSeconds));
        }

        try
        {
            await process.WaitForExitAsync(cts.Token).ConfigureAwait(false);
            return new CommandOutput(process.ExitCode, stdout.ToString(), stderr.ToString());
        }
        catch (OperationCanceledException)
        {
            TryKillTree(process.Id);
            return new CommandOutput(-2, stdout.ToString(), $"Command timed out or cancelled: {fileName}");
        }
    }

    public static string? FindExecutableOnPath(string name)
    {
        var pathEnv = Environment.GetEnvironmentVariable("PATH");
        if (string.IsNullOrWhiteSpace(pathEnv)) return null;

        var extensions = OperatingSystem.IsWindows()
            ? new[] { ".exe", ".cmd", ".bat", string.Empty }
            : new[] { string.Empty };

        foreach (var dir in pathEnv.Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries))
        {
            var trimmed = dir.Trim().Trim('"');
            if (trimmed.Length == 0) continue;
            foreach (var ext in extensions)
            {
                var candidate = Path.Combine(trimmed, name + ext);
                if (File.Exists(candidate)) return candidate;
            }
        }
        return null;
    }

    public static string RefreshPathFromSystem()
    {
        if (!OperatingSystem.IsWindows())
            return Environment.GetEnvironmentVariable("PATH") ?? string.Empty;

        var machine = Environment.GetEnvironmentVariable("PATH", EnvironmentVariableTarget.Machine) ?? string.Empty;
        var user = Environment.GetEnvironmentVariable("PATH", EnvironmentVariableTarget.User) ?? string.Empty;
        var current = Environment.GetEnvironmentVariable("PATH") ?? string.Empty;

        var merged = MergePathEntries(machine, user, current);
        Environment.SetEnvironmentVariable("PATH", merged, EnvironmentVariableTarget.Process);
        return merged;
    }

    public static string MergePathEntries(params string[] sources)
    {
        var seen = new HashSet<string>(OperatingSystem.IsWindows() ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal);
        var parts = new List<string>();
        foreach (var src in sources)
        {
            if (string.IsNullOrWhiteSpace(src)) continue;
            foreach (var raw in src.Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries))
            {
                var entry = raw.Trim().Trim('"');
                if (entry.Length > 0 && seen.Add(entry))
                {
                    parts.Add(entry);
                }
            }
        }
        return string.Join(Path.PathSeparator, parts);
    }

    public static void TryKillTree(int pid)
    {
        if (pid <= 4 || pid == Environment.ProcessId) return;
        try
        {
            using var proc = Process.GetProcessById(pid);
            proc.Kill(entireProcessTree: true);
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or System.ComponentModel.Win32Exception)
        {
            // Process already exited or access denied
        }
    }
}
