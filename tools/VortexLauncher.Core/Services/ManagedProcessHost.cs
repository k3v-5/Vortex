using System.Diagnostics;

namespace VortexLauncher.Core.Services;

public sealed class ManagedProcessSlot
{
    private readonly object _sync = new();
    private readonly string _prefix;
    private readonly Action<string, string> _emitLog;
    private readonly Action _onChanged;
    private readonly Queue<string> _errorLines = new();

    private Process? _process;
    private string? _lastError;

    public ManagedProcessSlot(string prefix, Action<string, string> emitLog, Action onChanged)
    {
        _prefix = prefix;
        _emitLog = emitLog;
        _onChanged = onChanged;
    }

    public bool IsAlive
    {
        get { lock (_sync) return _process is not null && !SafeHasExited(_process); }
    }

    public int? Pid
    {
        get { lock (_sync) return _process is not null && !SafeHasExited(_process) ? _process.Id : null; }
    }

    public string? LastError
    {
        get { lock (_sync) return _lastError; }
    }

    public bool HasExitedUnexpectedly
    {
        get
        {
            lock (_sync)
            {
                return _process is not null && SafeHasExited(_process) && !string.IsNullOrEmpty(_lastError);
            }
        }
    }

    public void ClearError()
    {
        lock (_sync)
        {
            _lastError = null;
            _errorLines.Clear();
        }
    }

    public Process? Start(ProcessStartInfo psi)
    {
        Stop();
        ClearError();

        var proc = new Process { StartInfo = psi, EnableRaisingEvents = true };
        proc.OutputDataReceived += (_, e) =>
        {
            if (string.IsNullOrWhiteSpace(e.Data)) return;
            CaptureIfError(e.Data);
            _emitLog("info", $"[{_prefix}] {e.Data}");
        };
        proc.ErrorDataReceived += (_, e) =>
        {
            if (string.IsNullOrWhiteSpace(e.Data)) return;
            CaptureErrorLine(e.Data);
            _emitLog("warn", $"[{_prefix}] {e.Data}");
        };
        proc.Exited += (_, _) =>
        {
            int code = -1;
            try { code = proc.ExitCode; } catch (InvalidOperationException) { }
            lock (_sync)
            {
                if (!ReferenceEquals(_process, proc)) return;
                if (code != 0)
                {
                    var detail = _errorLines.Count > 0 ? string.Join(" | ", _errorLines.TakeLast(2)) : $"Exit code {code}";
                    _lastError = detail;
                    _emitLog("err", $"[{_prefix}] Detenido con error ({code}): {detail}");
                }
            }
            _onChanged();
        };

        if (!proc.Start())
        {
            lock (_sync) { _lastError = $"No se pudo iniciar el proceso {_prefix}."; }
            return null;
        }

        lock (_sync) { _process = proc; }
        proc.BeginOutputReadLine();
        proc.BeginErrorReadLine();
        _onChanged();
        return proc;
    }

    public void SetManualError(string message)
    {
        lock (_sync) { _lastError = message; }
        _onChanged();
    }

    public int? Stop()
    {
        int? killedPid = null;
        lock (_sync)
        {
            if (_process is not null && !SafeHasExited(_process))
            {
                killedPid = _process.Id;
                ProcessRunnerService.TryKillTree(killedPid.Value);
            }
            _process = null;
        }
        _onChanged();
        return killedPid;
    }

    private void CaptureIfError(string line)
    {
        if (line.Contains("28P01", StringComparison.OrdinalIgnoreCase)
            || line.Contains("fail:", StringComparison.OrdinalIgnoreCase)
            || line.Contains("Exception", StringComparison.OrdinalIgnoreCase)
            || line.Contains("FATAL:", StringComparison.OrdinalIgnoreCase)
            || line.Contains("EADDRINUSE", StringComparison.OrdinalIgnoreCase))
        {
            CaptureErrorLine(line);
        }
    }

    private void CaptureErrorLine(string line)
    {
        var trimmed = line.Trim();
        if (trimmed.Length == 0 || trimmed.StartsWith("at ", StringComparison.Ordinal)) return;
        lock (_sync)
        {
            if (_errorLines.Count >= 6) _errorLines.Dequeue();
            _errorLines.Enqueue(trimmed.Length > 220 ? trimmed[..220] : trimmed);
        }
    }

    private static bool SafeHasExited(Process p)
    {
        try { return p.HasExited; } catch (InvalidOperationException) { return true; }
    }
}
