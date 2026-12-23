using System;
using System.Collections.Generic;

namespace Vortex.Infrastructure.Services.SupportCopilot;

public enum CopilotIntent
{
    ExplicitEscalation,
    Permissions,
    ValidationError,
    LiveDataQuery,
    CompanyPolicy,
    ScreenHowTo,
    CrossModuleHelp
}

public static class CopilotComplexityTiers
{
    public const string Fast = "FAST";
    public const string Standard = "STANDARD";
    public const string Complex = "COMPLEX";
}

public sealed record CopilotOrchestrationPlan(
    CopilotIntent Intent,
    string ComplexityTier,
    bool RequireDeterministic,
    bool RestrictRagToActiveScreen,
    bool EnableAbstentionGate,
    IReadOnlyList<string> AllowedMcpTools,
    bool IncludePermissionsInPrompt,
    string Reasoning);
