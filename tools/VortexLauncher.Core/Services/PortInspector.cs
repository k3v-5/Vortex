using System.Diagnostics;
using System.Net.Sockets;
using VortexLauncher.Core.Models;

namespace VortexLauncher.Core.Services;

public static class PortInspector
{
    public static readonly (int Port, string LabelEs, string LabelEn, bool Expected)[] TrackedPorts =
    [
        (3000, "Frontend Web (Vite / Grafana)", "Web Frontend (Vite / Grafana)", true),
        (5175, "Backend Vortex.Api", "Vortex.Api Backend", true),
        (5432, "PostgreSQL 17", "PostgreSQL 17", true),
        (11434, "Ollama (IA Local)", "Ollama (Local AI)", false)
    ];

    public static async Task<bool> IsTcpPortOpenAsync(int port, int timeoutMs = 350, string host = "127.0.0.1")
    {
        using var client = new TcpClient();
        try
        {
            var connectTask = client.ConnectAsync(host, port);
            var completed = await Task.WhenAny(connectTask, Task.Delay(timeoutMs)).ConfigureAwait(false);
            if (completed != connectTask) return false;
            await connectTask.ConfigureAwait(false);
            return client.Connected;
        }
        catch (Exception ex) when (ex is SocketException or ObjectDisposedException or InvalidOperationException)
        {
            return false;
        }
    }

    public static async Task<bool> IsHttpHealthyAsync(string url, int timeoutMs = 900)
    {
        using var http = new HttpClient { Timeout = TimeSpan.FromMilliseconds(timeoutMs) };
        try
        {
            using var resp = await http.GetAsync(url).ConfigureAwait(false);
            return (int)resp.StatusCode >= 200 && (int)resp.StatusCode < 500;
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            return false;
        }
    }

    public static Dictionary<int, int> ParseNetstatListeners(string netstatOutput)
    {
        var map = new Dictionary<int, int>();
        foreach (var raw in netstatOutput.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries))
        {
            var parts = raw.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 5) continue;
            if (!parts[0].Equals("TCP", StringComparison.OrdinalIgnoreCase)) continue;
            if (!parts[3].Equals("LISTENING", StringComparison.OrdinalIgnoreCase)) continue;

            var localEndpoint = parts[1];
            var colonIdx = localEndpoint.LastIndexOf(':');
            if (colonIdx < 0) continue;

            if (int.TryParse(localEndpoint[(colonIdx + 1)..], out var port) &&
                int.TryParse(parts[4], out var pid) &&
                pid > 0)
            {
                map.TryAdd(port, pid);
            }
        }
        return map;
    }

    public static async Task<IReadOnlyList<PortStatus>> InspectTrackedPortsAsync(int activeDbPort = 5432)
    {
        var listenerPids = await GetListenerPidMapAsync().ConfigureAwait(false);
        var ports = TrackedPorts.Select(item => item.Port == 5432 && activeDbPort != 5432
            ? (Port: activeDbPort, LabelEs: "PostgreSQL 17 (Portátil)", LabelEn: "PostgreSQL 17 (Portable)", Expected: true)
            : item);
        var tasks = ports.Select(async item =>
        {
            var open = await IsTcpPortOpenAsync(item.Port).ConfigureAwait(false);
            int? pid = open && listenerPids.TryGetValue(item.Port, out var p) ? p : null;
            string? procName = pid.HasValue ? TryGetProcessName(pid.Value) : null;

            var healthy = open;
            if (open && item.Port == 5175)
            {
                healthy = await IsHttpHealthyAsync("http://127.0.0.1:5175/health").ConfigureAwait(false)
                    || await IsHttpHealthyAsync("http://127.0.0.1:5175/scalar/v1").ConfigureAwait(false);
            }
            else if (open && item.Port == 3000)
            {
                healthy = await IsHttpHealthyAsync("http://127.0.0.1:3000").ConfigureAwait(false);
            }
            else if (open && item.Port == 11434)
            {
                healthy = await IsHttpHealthyAsync("http://127.0.0.1:11434/api/tags").ConfigureAwait(false);
            }

            return new PortStatus(item.Port, item.LabelEs, item.LabelEn, open, pid, procName, healthy, item.Expected);
        });

        return await Task.WhenAll(tasks).ConfigureAwait(false);
    }

    public static async Task<LauncherResult<string>> FreePortAsync(int port)
    {
        var allowed = TrackedPorts.Any(t => t.Port == port) || (port >= 5433 && port <= 5439);
        if (!allowed)
        {
            return LauncherResult<string>.Fail($"Puerto {port} no está en la lista permitida.");
        }

        var map = await GetListenerPidMapAsync().ConfigureAwait(false);
        if (!map.TryGetValue(port, out var pid))
        {
            return LauncherResult<string>.Ok($"El puerto {port} ya está libre.");
        }

        if (pid <= 4 || pid == Environment.ProcessId)
        {
            return LauncherResult<string>.Fail($"No se puede terminar el proceso de sistema PID {pid}.");
        }

        var name = TryGetProcessName(pid) ?? "desconocido";
        ProcessRunnerService.TryKillTree(pid);
        await Task.Delay(350).ConfigureAwait(false);
        var stillOpen = await IsTcpPortOpenAsync(port).ConfigureAwait(false);
        return stillOpen
            ? LauncherResult<string>.Fail($"El puerto {port} sigue ocupado (PID {pid} · {name}). Puede requerir permisos de administrador.")
            : LauncherResult<string>.Ok($"Puerto {port} liberado (terminado {name}, PID {pid}).");
    }

    private static async Task<Dictionary<int, int>> GetListenerPidMapAsync()
    {
        if (!OperatingSystem.IsWindows()) return new Dictionary<int, int>();
        var output = await ProcessRunnerService.RunAsync("netstat", ["-ano", "-p", "TCP"], timeoutSeconds: 8).ConfigureAwait(false);
        return output.ExitCode == 0 ? ParseNetstatListeners(output.StdOut) : new Dictionary<int, int>();
    }

    private static string? TryGetProcessName(int pid)
    {
        try
        {
            using var proc = Process.GetProcessById(pid);
            return proc.ProcessName;
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or System.ComponentModel.Win32Exception)
        {
            return null;
        }
    }
}
