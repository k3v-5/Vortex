using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.ScreenControl.DTOs;
using Vortex.Application.Features.SupportCopilot;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Services.ScreenControl;

namespace Vortex.Infrastructure.Services.SupportCopilot;

public partial class ScreenSupportCopilotService
{
    private sealed record RagControlResolution(
        string SanitizedPrompt,
        string RewrittenQuery,
        string ActiveLlmMode,
        bool AllowRecordLevelLookup,
        bool PiiMaskingRequired,
        bool IsSuperAdmin,
        IReadOnlyCollection<string> Roles,
        IReadOnlyList<RagChunkHitDto> RagHits,
        string? GuideCode,
        string? GuideTitle,
        bool IncludeTechnicalReferences);

    private async Task<RagControlResolution> ResolveRagAndControlContextAsync(
        int companyId,
        int userId,
        string screenKey,
        string rawPrompt,
        string language,
        IReadOnlyList<CopilotConversationTurnDto>? conversationHistory,
        string? screenTitle,
        CancellationToken ct)
    {
        if (_screenControlService == null)
        {
            string simpleRewrite = CopilotQueryRewriter.RewriteForRetrieval(rawPrompt, conversationHistory, screenKey, screenTitle);
            return new RagControlResolution(
                rawPrompt, simpleRewrite, "LOCAL_LLM", true, true,
                false, Array.Empty<string>(), Array.Empty<RagChunkHitDto>(), null, null, false);
        }

        var flagsRes = await _screenControlService.GetEffectiveFlagsAsync(companyId, ct);
        var flags = flagsRes.IsSuccess ? flagsRes.Value : null;

        string llmMode = !string.IsNullOrWhiteSpace(flags?.LlmMode) ? flags!.LlmMode : "LOCAL_LLM";
        bool allowRecordLevelLookup = flags?.AllowRecordLevelLookup ?? true;
        bool piiRequired = flags?.PiiMaskingRequired ?? true;
        string sanitizedPrompt = (piiRequired && _piiGuard != null)
            ? _piiGuard.Redact(rawPrompt).RedactedText
            : rawPrompt;

        var user = await _context.SystemUsers
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == userId && !u.IsDeleted, ct);
        bool isSuperAdmin = user?.IsSuperAdmin ?? false;
        var roles = await _context.UserRoleAssignments
            .AsNoTracking()
            .Where(a => a.UserId == userId && (!a.CompanyId.HasValue || a.CompanyId == companyId) && !a.IsDeleted)
            .Join(_context.SecurityRoles, a => a.RoleId, r => r.Id, (a, r) => r.Code)
            .Distinct()
            .ToListAsync(ct);

        string callerSensitivity = ScreenSensitivityResolver.ResolveMaxSensitivity(isSuperAdmin, roles, canExecute: false, canUpdate: false);
        bool includeTechnical = isSuperAdmin
            || string.Equals(callerSensitivity, ScreenSensitivityLevels.Restricted, StringComparison.Ordinal)
            || roles.Any(r => r.Contains("SUPPORT", StringComparison.OrdinalIgnoreCase)
                           || r.Contains("SOPORTE", StringComparison.OrdinalIgnoreCase));

        var plan = CopilotOrchestrator.BuildPlan(sanitizedPrompt, null, screenKey);
        string rewrittenQuery = CopilotQueryRewriter.RewriteForRetrieval(
            sanitizedPrompt, conversationHistory, screenKey, screenTitle);

        IReadOnlyList<RagChunkHitDto> ragHits = Array.Empty<RagChunkHitDto>();
        if ((flags?.RagEnabled ?? true) && _ragKnowledgeService != null
            && plan.Intent is not (CopilotIntent.Permissions or CopilotIntent.ExplicitEscalation))
        {
            var candidates = new List<RagChunkHitDto>();
            var seenIds = new HashSet<int>();
            var ragBudgetSw = Stopwatch.StartNew();
            var ragStageBudgetCutoff = TimeSpan.FromSeconds(3.2);

            // Stage 1: Wide recall (active-screen scoped first for how-to/validation/policy)
            var primaryRes = await _ragKnowledgeService.SearchAsync(
                userId,
                companyId,
                new RagSearchRequest(rewrittenQuery, screenKey, TopK: 16, RestrictToActiveScreen: plan.RestrictRagToActiveScreen),
                isSuperAdmin,
                roles,
                ct);
            if (primaryRes.IsSuccess)
            {
                foreach (var hit in primaryRes.Value.Hits)
                    if (seenIds.Add(hit.ChunkId)) candidates.Add(hit);
            }

            // Stage 1b: Always ensure active-screen rules/audited knowledge enter the candidate pool (within <= 4s RAG budget)
            bool hasActiveRuleOrKnowledge = !string.IsNullOrWhiteSpace(screenKey) && candidates.Any(h =>
                string.Equals(h.ScreenKey, screenKey, StringComparison.OrdinalIgnoreCase)
                && (string.Equals(h.SourceType, "BUSINESS_RULE", StringComparison.OrdinalIgnoreCase)
                    || string.Equals(h.SourceType, "AUDITED_KNOWLEDGE", StringComparison.OrdinalIgnoreCase)));

            if (!string.IsNullOrWhiteSpace(screenKey) && !hasActiveRuleOrKnowledge && ragBudgetSw.Elapsed < ragStageBudgetCutoff)
            {
                var scopedRes = await _ragKnowledgeService.SearchAsync(
                    userId,
                    companyId,
                    new RagSearchRequest(rewrittenQuery, screenKey, TopK: 10, RestrictToActiveScreen: true),
                    isSuperAdmin,
                    roles,
                    ct);
                if (scopedRes.IsSuccess)
                {
                    foreach (var hit in scopedRes.Value.Hits)
                        if (seenIds.Add(hit.ChunkId)) candidates.Add(hit);
                }
            }

            // Stage 1c: Broaden recall if scoped search returned fewer than 4 hits (within <= 4s RAG budget)
            if (plan.RestrictRagToActiveScreen && candidates.Count < 4 && ragBudgetSw.Elapsed < ragStageBudgetCutoff)
            {
                var broadRes = await _ragKnowledgeService.SearchAsync(
                    userId,
                    companyId,
                    new RagSearchRequest(rewrittenQuery, screenKey, TopK: 12, RestrictToActiveScreen: false),
                    isSuperAdmin,
                    roles,
                    ct);
                if (broadRes.IsSuccess)
                {
                    foreach (var hit in broadRes.Value.Hits)
                        if (seenIds.Add(hit.ChunkId)) candidates.Add(hit);
                }
            }

            // Stage 2: Contextual reranker + abstention noise filter
            var reranked = RagContextualReranker.RerankAndEvaluate(
                candidates,
                rewrittenQuery,
                screenKey,
                companyId,
                maxResults: 5,
                enableAbstentionGate: plan.EnableAbstentionGate);
            ragHits = reranked.Hits;
            _logger.LogDebug(
                "RAG v2 reranked {CandidateCount} -> {KeptCount} hits (Grounded={Grounded}, TopScore={TopScore}, Intent={Intent}, Screen={Screen})",
                candidates.Count, ragHits.Count, reranked.IsGrounded, reranked.TopRerankScore, plan.Intent, screenKey);
        }

        string? guideCode = null;
        string? guideTitle = null;
        if ((flags?.VisualGuidesEnabled ?? true) && _visualGuideService != null)
        {
            var guidesRes = await _visualGuideService.GetApprovedGuidesForScreenAsync(
                userId, companyId, screenKey, isSuperAdmin, roles, ct);
            if (guidesRes.IsSuccess && guidesRes.Value.Count > 0)
            {
                guideCode = guidesRes.Value[0].GuideCode;
                guideTitle = string.Equals(language, "en", StringComparison.OrdinalIgnoreCase)
                    ? guidesRes.Value[0].TitleEn
                    : guidesRes.Value[0].TitleEs;
            }
        }

        return new RagControlResolution(
            sanitizedPrompt, rewrittenQuery, llmMode, allowRecordLevelLookup, piiRequired,
            isSuperAdmin, roles, ragHits, guideCode, guideTitle, includeTechnical);
    }

    private async Task<CopilotProviderReply> GenerateOrchestratedReplyAsync(
        int companyId,
        string configuredProviderKey,
        CopilotPromptContext promptContext,
        CancellationToken ct)
    {
        var plan = CopilotOrchestrator.BuildPlan(
            promptContext.UserPrompt,
            promptContext.ActiveScreenErrors,
            promptContext.ScreenKey);

        // Groundedness Abstention Gate: abstain cleanly when RAG v2 + tenant rules/knowledge have zero domain overlap
        bool noGroundedRag = promptContext.RagHits == null || promptContext.RagHits.Count == 0;
        if (plan.Intent == CopilotIntent.CompanyPolicy
            && noGroundedRag
            && !HasQueryRelevantRuleOrKnowledge(promptContext))
        {
            bool isEn = string.Equals(promptContext.Language, "en", StringComparison.OrdinalIgnoreCase);
            string abstainText = isEn
                ? $"I did not find a verified company policy matching that question in **{promptContext.ScreenTitle}**. You can open the visual guide or transfer to a support executive for confirmation."
                : $"No encontré una política verificada en **{promptContext.ScreenTitle}** que responda con certeza a esa consulta. Puedes consultar la guía visual o escalar con un ejecutivo de soporte para confirmarlo.";
            abstainText = CopilotOrchestrator.AppendVerifiedUiActions(abstainText, promptContext, plan, isEn);
            return new CopilotProviderReply(
                IsAvailable: true,
                ProviderKey: "LOCAL_RULE_ENGINE",
                ReplyText: abstainText,
                ConfidenceScore: 0.72m,
                MatchedRuleOrTopicCode: "GROUNDEDNESS_ABSTENTION",
                LatencyMs: 0);
        }

        var executor = _llmChainExecutor ?? new LlmChainExecutor(_aiProviders, null, null, null, _llmOptions);
        var execution = await executor.ExecuteAsync(
            promptContext,
            plan,
            promptContext.ConfiguredProviderKey ?? configuredProviderKey,
            tryConsumeQuotaAsync: _quotaService == null
                ? null
                : async (estTokens, token) =>
                {
                    var q = await _quotaService.ConsumeUsageAsync(companyId, estTokens, enforceLimit: true, token);
                    return q.IsSuccess;
                },
            ct);

        if (plan.RequireDeterministic && _quotaService != null)
        {
            await _quotaService.ConsumeUsageAsync(companyId, 60, enforceLimit: false, ct);
        }

        return execution.Reply;
    }

    private static bool HasQueryRelevantRuleOrKnowledge(CopilotPromptContext context)
    {
        var normPrompt = (context.UserPrompt ?? string.Empty).ToLowerInvariant()
            .Split(new[] { ' ', ',', '.', '?', '!', '¿', '¡', ':', ';', '-', '_' }, StringSplitOptions.RemoveEmptyEntries)
            .Where(t => t.Length >= 4 && !IsGenericPolicyWord(t))
            .ToArray();
        if (normPrompt.Length == 0) return true;

        foreach (var k in context.MatchingKnowledgeEntries)
        {
            string hay = $"{k.QuestionPattern} {k.OfficialGuidanceEs} {k.OfficialGuidanceEn}".ToLowerInvariant();
            if (normPrompt.Any(t => hay.Contains(t, StringComparison.Ordinal))) return true;
        }
        foreach (var r in context.TenantBusinessRules)
        {
            string hay = r.ToLowerInvariant();
            if (normPrompt.Any(t => hay.Contains(t, StringComparison.Ordinal))) return true;
        }
        return false;
    }

    private static bool IsGenericPolicyWord(string t) =>
        t is "politica" or "política" or "politicas" or "políticas" or "regla" or "reglas" or "norma" or "normas"
            or "interna" or "interno" or "empresa" or "cual" or "cuál" or "como" or "cómo" or "para"
            or "aplica" or "aplican" or "vigente" or "vigentes" or "actual" or "actuales" or "sistema"
            or "policy" or "policies" or "rule" or "rules" or "internal" or "company"
            or "what" or "does" or "apply" or "applies" or "this" or "that";

    private static bool IsAuthoritativePermissionsQuery(string? prompt) =>
        CopilotOrchestrator.BuildPlan(prompt, null, null).Intent == CopilotIntent.Permissions;
}
