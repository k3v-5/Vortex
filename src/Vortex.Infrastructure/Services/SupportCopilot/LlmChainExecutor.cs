using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Vortex.Application.Features.SupportCopilot;

namespace Vortex.Infrastructure.Services.SupportCopilot;

/// <summary>
/// Executes an ordered multi-LLM fallback chain (Tier 0 deterministic -> Tier 1 configured primary LLM ->
/// Tier 2 configured fallback LLM -> Tier 3 deterministic safety net) guarded by per-node circuit breakers
/// and dynamic configuration via <see cref="IOptionsMonitor{CopilotLlmOptions}"/>.
/// </summary>
public sealed class LlmChainExecutor
{
    private readonly IReadOnlyList<ICopilotAiProvider> _providers;
    private readonly IConfiguration? _configuration;
    private readonly LlmCircuitBreaker _circuitBreaker;
    private readonly ILogger<LlmChainExecutor>? _logger;
    private readonly IOptionsMonitor<CopilotLlmOptions>? _llmOptions;

    public LlmChainExecutor(
        IEnumerable<ICopilotAiProvider> providers,
        IConfiguration? configuration = null,
        LlmCircuitBreaker? circuitBreaker = null,
        ILogger<LlmChainExecutor>? logger = null,
        IOptionsMonitor<CopilotLlmOptions>? llmOptions = null)
    {
        _providers = providers?.ToList() ?? new List<ICopilotAiProvider>();
        _configuration = configuration;
        _circuitBreaker = circuitBreaker ?? new LlmCircuitBreaker();
        _logger = logger;
        _llmOptions = llmOptions;
    }

    public async Task<LlmChainExecutionResult> ExecuteAsync(
        CopilotPromptContext baseContext,
        CopilotOrchestrationPlan plan,
        string configuredPrimaryProviderKey,
        Func<int, CancellationToken, Task<bool>>? tryConsumeQuotaAsync,
        CancellationToken ct = default)
    {
        var trail = new List<string>();
        var options = ResolveCurrentOptions();
        string llmMode = string.IsNullOrWhiteSpace(baseContext.ActiveLlmMode)
            ? "LOCAL_LLM"
            : baseContext.ActiveLlmMode.Trim();

        var resolved = options.ResolveEffectiveTarget(
            configuredPrimaryProviderKey,
            baseContext.ConfiguredModelName,
            baseContext.ConfiguredEndpointUrl,
            llmMode);

        if (plan.RequireDeterministic
            || llmMode.Equals(CopilotProviders.LocalRuleOnly, StringComparison.OrdinalIgnoreCase)
            || resolved.ProviderKey.Equals(CopilotProviders.LocalRuleEngine, StringComparison.OrdinalIgnoreCase))
        {
            var local = SelectRequiredRuleEngine();
            var reply = await local.GenerateResponseAsync(baseContext, ct);
            trail.Add("TIER0_LOCAL_RULE_ENGINE:OK");
            return new LlmChainExecutionResult(reply, "TIER0_LOCAL_RULE_ENGINE", 1, trail);
        }

        var chain = BuildChain(baseContext, configuredPrimaryProviderKey);
        int configuredTimeoutSec = Math.Clamp(
            options.TimeoutSeconds > 0 ? options.TimeoutSeconds : (_configuration?.GetValue<int?>("Copilot:TimeoutSeconds") ?? 15),
            3,
            120);
        int effectiveLlmBudgetSec = configuredTimeoutSec <= 15 ? Math.Max(4, configuredTimeoutSec - 4) : configuredTimeoutSec;
        var chainSw = Stopwatch.StartNew();
        int attempts = 0;

        foreach (var node in chain)
        {
            if (!node.Enabled) continue;
            if (!MeetsComplexity(plan.ComplexityTier, node.MinComplexityTier))
            {
                trail.Add($"{node.Name}:SKIPPED_COMPLEXITY");
                continue;
            }

            string normalizedNodeKey = CopilotProviders.Normalize(node.ProviderKey);
            bool isDeterministic = normalizedNodeKey.Equals(CopilotProviders.LocalRuleEngine, StringComparison.OrdinalIgnoreCase);
            string breakerKey = $"{node.Name}|{normalizedNodeKey}|{node.ModelName}";

            if (!isDeterministic && !_circuitBreaker.CanAttempt(breakerKey))
            {
                trail.Add($"{node.Name}:CIRCUIT_OPEN");
                continue;
            }

            int nodeTimeoutSec = Math.Clamp(node.TimeoutSeconds, 2, 120);
            if (!isDeterministic)
            {
                double remainingBudgetSec = effectiveLlmBudgetSec - chainSw.Elapsed.TotalSeconds;
                if (remainingBudgetSec < 1.5)
                {
                    trail.Add($"{node.Name}:BUDGET_EXCEEDED");
                    continue;
                }
                nodeTimeoutSec = Math.Min(nodeTimeoutSec, Math.Max(2, (int)Math.Ceiling(remainingBudgetSec)));
            }

            if (!isDeterministic && tryConsumeQuotaAsync != null)
            {
                int estTokens = 300 + (baseContext.RagHits?.Count ?? 0) * 120;
                bool allowed = await tryConsumeQuotaAsync(estTokens, ct);
                if (!allowed)
                {
                    trail.Add($"{node.Name}:QUOTA_EXCEEDED");
                    continue;
                }
            }

            var provider = SelectProviderOrNull(normalizedNodeKey);
            if (provider == null)
            {
                trail.Add($"{node.Name}:PROVIDER_NOT_REGISTERED");
                continue;
            }

            var nodeContext = isDeterministic
                ? baseContext
                : baseContext with
                {
                    ConfiguredProviderKey = normalizedNodeKey,
                    ConfiguredModelName = node.ModelName ?? resolved.ModelName ?? baseContext.ConfiguredModelName,
                    ConfiguredEndpointUrl = node.EndpointUrl ?? resolved.EndpointUrl ?? baseContext.ConfiguredEndpointUrl
                };

            attempts++;
            using var nodeCts = isDeterministic ? null : CancellationTokenSource.CreateLinkedTokenSource(ct);
            if (nodeCts != null)
            {
                nodeCts.CancelAfter(TimeSpan.FromSeconds(nodeTimeoutSec));
            }

            CopilotProviderReply reply;
            try
            {
                reply = await provider.GenerateResponseAsync(nodeContext, nodeCts?.Token ?? ct);
            }
            catch (OperationCanceledException) when (!isDeterministic && !ct.IsCancellationRequested)
            {
                _circuitBreaker.RecordFailure(breakerKey);
                trail.Add($"{node.Name}:TIMEOUT");
                continue;
            }

            if (reply.IsAvailable)
            {
                if (!isDeterministic) _circuitBreaker.RecordSuccess(breakerKey);
                trail.Add($"{node.Name}:OK");
                _logger?.LogInformation(
                    "LLM chain resolved by {Node} ({Provider}/{Model}) in {Attempts} attempt(s). Intent={Intent}, Trail={Trail}",
                    node.Name, normalizedNodeKey, node.ModelName ?? "default", attempts, plan.Intent, string.Join(" -> ", trail));
                return new LlmChainExecutionResult(reply, node.Name, attempts, trail);
            }

            if (!isDeterministic)
            {
                bool isGuardrailOnly = reply.EscalationReason?.Contains("Output guardrail", StringComparison.OrdinalIgnoreCase) == true;
                if (!isGuardrailOnly) _circuitBreaker.RecordFailure(breakerKey);
            }
            trail.Add($"{node.Name}:FAIL({reply.EscalationReason ?? "UNAVAILABLE"})");
        }

        var fallback = SelectRequiredRuleEngine();
        var fallbackReply = await fallback.GenerateResponseAsync(baseContext, ct);
        attempts++;
        trail.Add("SAFETY_NET_LOCAL_RULE_ENGINE:OK");
        return new LlmChainExecutionResult(fallbackReply, "SAFETY_NET_LOCAL_RULE_ENGINE", attempts, trail);
    }

    public IReadOnlyList<LlmChainNodeConfig> BuildChain(
        CopilotPromptContext context,
        string configuredPrimaryProviderKey)
    {
        var options = ResolveCurrentOptions();

        if (!options.ForceGlobalProvider)
        {
            var configuredNodes = _configuration?.GetSection("Copilot:ProviderChain").Get<List<LlmChainNodeConfig>>();
            if (configuredNodes is { Count: > 0 })
                return configuredNodes;

            if (options.ProviderChain is { Count: > 0 })
            {
                return options.ProviderChain
                    .Select(n => new LlmChainNodeConfig(
                        n.Name,
                        CopilotProviders.Normalize(n.ProviderKey),
                        n.ModelName,
                        n.EndpointUrl,
                        n.TimeoutSeconds,
                        n.MinComplexityTier,
                        n.Enabled))
                    .ToList();
            }
        }

        var resolved = options.ResolveEffectiveTarget(
            configuredPrimaryProviderKey,
            context.ConfiguredModelName,
            context.ConfiguredEndpointUrl,
            context.ActiveLlmMode);

        int timeoutSeconds = Math.Clamp(
            options.TimeoutSeconds > 0 ? options.TimeoutSeconds : (_configuration?.GetValue<int?>("Copilot:TimeoutSeconds") ?? 15),
            3,
            120);

        var nodes = new List<LlmChainNodeConfig>
        {
            new(
                Name: "TIER1_PRIMARY",
                ProviderKey: resolved.ProviderKey,
                ModelName: resolved.ModelName,
                EndpointUrl: resolved.EndpointUrl,
                TimeoutSeconds: timeoutSeconds,
                MinComplexityTier: CopilotComplexityTiers.Fast,
                Enabled: true)
        };

        string? fallbackEndpoint = FirstNonBlank(options.FallbackEndpointUrl, _configuration?["Copilot:FallbackEndpointUrl"]);
        string? fallbackModel = FirstNonBlank(options.FallbackModelName, _configuration?["Copilot:FallbackModelName"]);
        string? fallbackProviderRaw = FirstNonBlank(options.FallbackProvider, _configuration?["Copilot:FallbackProvider"]);
        string fallbackProvider = !string.IsNullOrWhiteSpace(fallbackProviderRaw)
            ? CopilotProviders.Normalize(fallbackProviderRaw)
            : CopilotProviders.OpenAiCompatible;

        bool hasFallback = !string.IsNullOrWhiteSpace(fallbackEndpoint)
            || !string.IsNullOrWhiteSpace(fallbackModel)
            || (!string.IsNullOrWhiteSpace(fallbackProviderRaw)
                && !string.Equals(fallbackProvider, resolved.ProviderKey, StringComparison.OrdinalIgnoreCase));

        if (hasFallback)
        {
            options.TryGetProviderSettings(fallbackProvider, out var fbSettings);
            nodes.Add(new LlmChainNodeConfig(
                Name: "TIER2_FALLBACK_LLM",
                ProviderKey: fallbackProvider,
                ModelName: fallbackModel ?? fbSettings?.ModelName,
                EndpointUrl: fallbackEndpoint ?? fbSettings?.EndpointUrl,
                TimeoutSeconds: Math.Max(timeoutSeconds, 18),
                MinComplexityTier: CopilotComplexityTiers.Fast,
                Enabled: true));
        }

        nodes.Add(new LlmChainNodeConfig(
            Name: "TIER3_LOCAL_RULE_ENGINE",
            ProviderKey: CopilotProviders.LocalRuleEngine,
            TimeoutSeconds: 2,
            MinComplexityTier: CopilotComplexityTiers.Fast,
            Enabled: true));

        return nodes;
    }

    private CopilotLlmOptions ResolveCurrentOptions()
    {
        if (_llmOptions != null)
            return _llmOptions.CurrentValue;

        var bound = new CopilotLlmOptions();
        _configuration?.GetSection(CopilotLlmOptions.SectionName).Bind(bound);
        return bound;
    }

    private ICopilotAiProvider? SelectProviderOrNull(string key)
    {
        string norm = CopilotProviders.Normalize(key);
        var exact = _providers.FirstOrDefault(p => string.Equals(p.ProviderKey, norm, StringComparison.OrdinalIgnoreCase));
        if (exact != null)
            return exact;

        if (CopilotProviders.IsOpenAiCompatibleFamily(norm))
            return _providers.FirstOrDefault(p => string.Equals(p.ProviderKey, CopilotProviders.OpenAiCompatible, StringComparison.OrdinalIgnoreCase));

        return null;
    }

    private ICopilotAiProvider SelectRequiredRuleEngine() =>
        _providers.First(p => string.Equals(p.ProviderKey, CopilotProviders.LocalRuleEngine, StringComparison.OrdinalIgnoreCase));

    private static bool MeetsComplexity(string requestTier, string nodeMinTier)
    {
        static int Rank(string t) => t.ToUpperInvariant() switch
        {
            CopilotComplexityTiers.Complex => 2,
            CopilotComplexityTiers.Standard => 1,
            _ => 0
        };
        return Rank(requestTier) >= Rank(nodeMinTier);
    }

    private static string? FirstNonBlank(params string?[] candidates) =>
        candidates.FirstOrDefault(c => !string.IsNullOrWhiteSpace(c))?.Trim();
}
