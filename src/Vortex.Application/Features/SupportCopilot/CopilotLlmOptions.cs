using System;
using System.Collections.Generic;

namespace Vortex.Application.Features.SupportCopilot;

public static class CopilotProviders
{
    public const string OllamaLocal = "OLLAMA_LOCAL";
    public const string OpenAi = "OPENAI";
    public const string OpenAiCompatible = "OPENAI_COMPATIBLE";
    public const string AzureOpenAi = "AZURE_OPENAI";
    public const string Anthropic = "ANTHROPIC";
    public const string Gemini = "GEMINI";
    public const string LocalRuleEngine = "LOCAL_RULE_ENGINE";
    public const string LocalRuleOnly = "LOCAL_RULE_ONLY";

    public static readonly IReadOnlySet<string> AllowedProviderKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        OllamaLocal,
        OpenAi,
        OpenAiCompatible,
        AzureOpenAi,
        Anthropic,
        Gemini,
        LocalRuleEngine,
        LocalRuleOnly
    };

    public static bool IsAllowed(string? providerKey) =>
        !string.IsNullOrWhiteSpace(providerKey) && AllowedProviderKeys.Contains(providerKey.Trim());

    public static string Normalize(string? providerKey)
    {
        if (string.IsNullOrWhiteSpace(providerKey))
            return string.Empty;

        string trimmed = providerKey.Trim().ToUpperInvariant();
        return trimmed switch
        {
            "OLLAMA" or OllamaLocal => OllamaLocal,
            OpenAi => OpenAi,
            OpenAiCompatible => OpenAiCompatible,
            AzureOpenAi => AzureOpenAi,
            "CLAUDE" or Anthropic => Anthropic,
            "GOOGLE" or Gemini => Gemini,
            LocalRuleOnly or LocalRuleEngine => LocalRuleEngine,
            _ => trimmed
        };
    }

    public static bool IsOpenAiCompatibleFamily(string? providerKey)
    {
        string norm = Normalize(providerKey);
        return norm is OllamaLocal or OpenAi or OpenAiCompatible or AzureOpenAi;
    }
}

public sealed class CopilotProviderSettings
{
    public bool Enabled { get; set; } = true;
    public string? EndpointUrl { get; set; }
    public string? ModelName { get; set; }
    public string? ApiKey { get; set; }
    public string? ApiVersion { get; set; }
    public int? MaxTokens { get; set; }
    public double? Temperature { get; set; }
}

public sealed class CopilotChainNodeOptions
{
    public string Name { get; set; } = string.Empty;
    public string ProviderKey { get; set; } = string.Empty;
    public string? ModelName { get; set; }
    public string? EndpointUrl { get; set; }
    public int TimeoutSeconds { get; set; } = 15;
    public string MinComplexityTier { get; set; } = "FAST";
    public bool Enabled { get; set; } = true;
}

public sealed class CopilotLlmOptions
{
    public const string SectionName = "Copilot";

    public string ActiveProvider { get; set; } = string.Empty;
    public bool ForceGlobalProvider { get; set; }
    public int TimeoutSeconds { get; set; } = 15;
    public Dictionary<string, CopilotProviderSettings> Providers { get; set; } = new(StringComparer.OrdinalIgnoreCase);

    // Flat configuration properties retained for backwards compatibility
    public string? LocalEndpointUrl { get; set; }
    public string? LocalModelName { get; set; }
    public string? LocalApiKey { get; set; }
    public string? EndpointUrl { get; set; }
    public string? ModelName { get; set; }
    public string? ApiKey { get; set; }
    public string? FallbackProvider { get; set; }
    public string? FallbackEndpointUrl { get; set; }
    public string? FallbackModelName { get; set; }
    public List<CopilotChainNodeOptions> ProviderChain { get; set; } = new();

    public bool TryGetProviderSettings(string? providerKey, out CopilotProviderSettings? settings)
    {
        settings = null;
        string norm = CopilotProviders.Normalize(providerKey);
        if (string.IsNullOrWhiteSpace(norm))
            return false;

        if (Providers != null)
        {
            if (Providers.TryGetValue(norm, out var exact) && exact != null)
            {
                settings = exact;
                return true;
            }

            foreach (var kv in Providers)
            {
                if (string.Equals(CopilotProviders.Normalize(kv.Key), norm, StringComparison.OrdinalIgnoreCase) && kv.Value != null)
                {
                    settings = kv.Value;
                    return true;
                }
            }
        }

        if (norm == CopilotProviders.OllamaLocal
            && (!string.IsNullOrWhiteSpace(LocalEndpointUrl) || !string.IsNullOrWhiteSpace(LocalModelName) || !string.IsNullOrWhiteSpace(LocalApiKey)))
        {
            settings = new CopilotProviderSettings
            {
                EndpointUrl = LocalEndpointUrl,
                ModelName = LocalModelName,
                ApiKey = LocalApiKey
            };
            return true;
        }

        if (norm is CopilotProviders.OpenAi or CopilotProviders.OpenAiCompatible or CopilotProviders.AzureOpenAi
            && (!string.IsNullOrWhiteSpace(EndpointUrl) || !string.IsNullOrWhiteSpace(ModelName) || !string.IsNullOrWhiteSpace(ApiKey)))
        {
            settings = new CopilotProviderSettings
            {
                EndpointUrl = EndpointUrl,
                ModelName = ModelName,
                ApiKey = ApiKey
            };
            return true;
        }

        return false;
    }

    public (string ProviderKey, string? ModelName, string? EndpointUrl) ResolveEffectiveTarget(
        string? tenantProvider,
        string? tenantModel,
        string? tenantEndpoint,
        string? activeLlmMode)
    {
        string mode = activeLlmMode?.Trim() ?? string.Empty;
        if (string.Equals(mode, CopilotProviders.LocalRuleOnly, StringComparison.OrdinalIgnoreCase))
        {
            return (CopilotProviders.LocalRuleEngine, null, null);
        }

        string globalActive = CopilotProviders.Normalize(ActiveProvider);
        bool hasGlobalActive = !string.IsNullOrWhiteSpace(globalActive);
        bool globalIsRealLlm = hasGlobalActive && !string.Equals(globalActive, CopilotProviders.LocalRuleEngine, StringComparison.OrdinalIgnoreCase);

        string tenantNorm = CopilotProviders.Normalize(tenantProvider);
        bool tenantIsEmptyOrRule = string.IsNullOrWhiteSpace(tenantNorm)
            || string.Equals(tenantNorm, CopilotProviders.LocalRuleEngine, StringComparison.OrdinalIgnoreCase);

        if (ForceGlobalProvider && hasGlobalActive)
        {
            if (string.Equals(globalActive, CopilotProviders.LocalRuleEngine, StringComparison.OrdinalIgnoreCase))
                return (CopilotProviders.LocalRuleEngine, null, null);

            TryGetProviderSettings(globalActive, out var globalCfg);
            return (globalActive, NullIfBlank(globalCfg?.ModelName), NullIfBlank(globalCfg?.EndpointUrl));
        }

        if (tenantIsEmptyOrRule && globalIsRealLlm)
        {
            TryGetProviderSettings(globalActive, out var globalCfg);
            return (globalActive, NullIfBlank(globalCfg?.ModelName), NullIfBlank(globalCfg?.EndpointUrl));
        }

        string effectiveKey = !string.IsNullOrWhiteSpace(tenantNorm)
            ? tenantNorm
            : (hasGlobalActive ? globalActive : CopilotProviders.OpenAiCompatible);

        if (string.Equals(effectiveKey, CopilotProviders.LocalRuleEngine, StringComparison.OrdinalIgnoreCase))
            return (CopilotProviders.LocalRuleEngine, null, null);

        TryGetProviderSettings(effectiveKey, out var effectiveCfg);

        string? resolvedModel = !string.IsNullOrWhiteSpace(tenantModel) && !IsLegacyDefaultModel(tenantModel, effectiveKey)
            ? tenantModel.Trim()
            : NullIfBlank(effectiveCfg?.ModelName);

        string? resolvedEndpoint = !string.IsNullOrWhiteSpace(tenantEndpoint) && !IsLegacyDefaultEndpoint(tenantEndpoint, effectiveKey)
            ? tenantEndpoint.Trim()
            : NullIfBlank(effectiveCfg?.EndpointUrl);

        return (effectiveKey, resolvedModel, resolvedEndpoint);
    }

    public static bool IsLegacyDefaultModel(string? modelName, string targetProviderKey)
    {
        if (string.IsNullOrWhiteSpace(modelName))
            return true;

        string trimmed = modelName.Trim();
        if (string.Equals(trimmed, "vortex-rule-copilot-v1", StringComparison.OrdinalIgnoreCase))
            return true;

        string normProvider = CopilotProviders.Normalize(targetProviderKey);
        return normProvider is not (CopilotProviders.OllamaLocal or CopilotProviders.OpenAiCompatible)
            && string.Equals(trimmed, "qwen2.5:3b", StringComparison.OrdinalIgnoreCase);
    }

    public static bool IsLegacyDefaultEndpoint(string? endpointUrl, string targetProviderKey)
    {
        if (string.IsNullOrWhiteSpace(endpointUrl))
            return true;

        string normProvider = CopilotProviders.Normalize(targetProviderKey);
        if (normProvider is CopilotProviders.OllamaLocal or CopilotProviders.OpenAiCompatible)
            return false;

        return endpointUrl.Contains(":11434/", StringComparison.OrdinalIgnoreCase)
            || endpointUrl.EndsWith(":11434", StringComparison.OrdinalIgnoreCase);
    }

    private static string? NullIfBlank(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
