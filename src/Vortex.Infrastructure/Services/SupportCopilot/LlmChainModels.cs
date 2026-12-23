using System.Collections.Generic;
using Vortex.Application.Features.SupportCopilot;

namespace Vortex.Infrastructure.Services.SupportCopilot;

public sealed record LlmChainNodeConfig(
    string Name,
    string ProviderKey,
    string? ModelName = null,
    string? EndpointUrl = null,
    int TimeoutSeconds = 12,
    string MinComplexityTier = CopilotComplexityTiers.Fast,
    bool Enabled = true);

public sealed record LlmChainExecutionResult(
    CopilotProviderReply Reply,
    string WinningNodeName,
    int Attempts,
    IReadOnlyList<string> AttemptTrail);
