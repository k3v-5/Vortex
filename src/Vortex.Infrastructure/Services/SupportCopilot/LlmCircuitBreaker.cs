using System;
using System.Collections.Concurrent;

namespace Vortex.Infrastructure.Services.SupportCopilot;

/// <summary>
/// Thread-safe per-provider circuit breaker preventing slow repeated retries against unhealthy LLM endpoints.
/// Opens after FailureThreshold failures within WindowSeconds and half-opens after CooldownSeconds.
/// </summary>
public sealed class LlmCircuitBreaker
{
    private sealed class BreakerState
    {
        public int ConsecutiveFailures;
        public DateTime FirstFailureUtc;
        public DateTime? OpenUntilUtc;
        public readonly object Gate = new();
    }

    private readonly ConcurrentDictionary<string, BreakerState> _states = new(StringComparer.OrdinalIgnoreCase);
    private readonly int _failureThreshold;
    private readonly TimeSpan _failureWindow;
    private readonly TimeSpan _cooldown;
    private readonly Func<DateTime> _utcNow;

    public LlmCircuitBreaker(
        int failureThreshold = 3,
        int windowSeconds = 60,
        int cooldownSeconds = 30,
        Func<DateTime>? utcNow = null)
    {
        _failureThreshold = Math.Max(1, failureThreshold);
        _failureWindow = TimeSpan.FromSeconds(Math.Max(5, windowSeconds));
        _cooldown = TimeSpan.FromSeconds(Math.Max(5, cooldownSeconds));
        _utcNow = utcNow ?? (() => DateTime.UtcNow);
    }

    public bool CanAttempt(string nodeKey)
    {
        if (!_states.TryGetValue(nodeKey, out var state))
            return true;

        lock (state.Gate)
        {
            if (state.OpenUntilUtc == null) return true;
            if (_utcNow() >= state.OpenUntilUtc.Value)
            {
                // Half-open probe allowed
                state.OpenUntilUtc = null;
                state.ConsecutiveFailures = Math.Max(0, _failureThreshold - 1);
                return true;
            }
            return false;
        }
    }

    public void RecordSuccess(string nodeKey)
    {
        if (!_states.TryGetValue(nodeKey, out var state))
            return;

        lock (state.Gate)
        {
            state.ConsecutiveFailures = 0;
            state.OpenUntilUtc = null;
            state.FirstFailureUtc = default;
        }
    }

    public void RecordFailure(string nodeKey)
    {
        var state = _states.GetOrAdd(nodeKey, _ => new BreakerState());
        DateTime now = _utcNow();

        lock (state.Gate)
        {
            if (state.FirstFailureUtc == default || (now - state.FirstFailureUtc) > _failureWindow)
            {
                state.FirstFailureUtc = now;
                state.ConsecutiveFailures = 1;
            }
            else
            {
                state.ConsecutiveFailures += 1;
            }

            if (state.ConsecutiveFailures >= _failureThreshold)
            {
                state.OpenUntilUtc = now.Add(_cooldown);
            }
        }
    }
}
