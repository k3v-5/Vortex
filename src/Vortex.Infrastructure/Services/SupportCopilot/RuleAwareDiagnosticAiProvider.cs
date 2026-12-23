using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.ScreenControl;
using Vortex.Application.Features.SupportCopilot;

namespace Vortex.Infrastructure.Services.SupportCopilot;

/// <summary>
/// Motor determinista de asistencia operativa y diagnóstico contextual por pantalla.
/// Combina errores en vivo, conocimiento curado, métricas reales del tenant, permisos RBAC y navegación directa.
/// </summary>
public partial class RuleAwareDiagnosticAiProvider : ICopilotAiProvider
{
    public string ProviderKey => "LOCAL_RULE_ENGINE";

    private readonly IOperationalRecordLookupService? _operationalLookup;

    public RuleAwareDiagnosticAiProvider(IOperationalRecordLookupService? operationalLookup = null)
    {
        _operationalLookup = operationalLookup;
    }

    private static readonly string[] EscalationTriggers =
    {
        "humano", "human", "ejecutivo", "executive", "soporte tecnico", "soporte técnico",
        "support team", "agente", "agent", "persona real", "real person",
        "escalate", "escalar", "transfer", "transferir", "levantar ticket"
    };

    public async Task<CopilotProviderReply> GenerateResponseAsync(
        CopilotPromptContext context,
        CancellationToken cancellationToken = default)
    {
        var sw = Stopwatch.StartNew();
        var prompt = context.UserPrompt?.Trim() ?? string.Empty;
        var retrievalPrompt = !string.IsNullOrWhiteSpace(context.RewrittenQuery)
            ? context.RewrittenQuery.Trim()
            : prompt;
        var normPrompt = NormalizeForMatch(prompt);
        var normRetrievalPrompt = NormalizeForMatch(retrievalPrompt);
        var isEnglish = string.Equals(context.Language, "en", StringComparison.OrdinalIgnoreCase);

        // 1. Solicitud explícita de atención humana / ejecutivo
        if (EscalationTriggers.Any(t => normPrompt.Contains(t)))
        {
            sw.Stop();
            return new CopilotProviderReply(
                IsAvailable: true,
                ProviderKey: ProviderKey,
                ReplyText: isEnglish
                    ? "Understood. I am transferring your conversation along with this screen's diagnostics to a support executive."
                    : "Entendido. Estoy canalizando tu conversación junto con el contexto de esta pantalla con un ejecutivo de soporte para atención directa.",
                ConfidenceScore: 0.95m,
                MatchedRuleOrTopicCode: "EXPLICIT_ESCALATION_REQUEST",
                LatencyMs: (int)sw.ElapsedMilliseconds,
                RecommendExecutiveEscalation: true,
                EscalationReason: isEnglish
                    ? "User requested transfer to human support executive."
                    : "El usuario solicitó transferencia directa con un ejecutivo de soporte."
            );
        }

        // 1b. Consulta autoritativa de permisos: devuelve únicamente lo que el usuario sí tiene concedido
        if (context.ActiveScreenErrors.Count == 0 && IsAuthoritativePermissionsIntent(normPrompt))
        {
            var permIntent = BuildPermissionsReply(context, isEnglish);
            sw.Stop();
            return new CopilotProviderReply(
                IsAvailable: true,
                ProviderKey: ProviderKey,
                ReplyText: permIntent.Body,
                ConfidenceScore: permIntent.Confidence,
                MatchedRuleOrTopicCode: permIntent.TopicCode,
                LatencyMs: (int)sw.ElapsedMilliseconds
            );
        }

        var sb = new StringBuilder();
        decimal confidence = 0.88m;
        string matchedCode = "CONTEXTUAL_ASSISTANCE";

        bool isPastedValidationPrompt = CopilotPastedErrorParser.IsPastedValidationErrorPrompt(prompt);

        // 2. Errores activos detectados en campos de la pantalla
        if (context.ActiveScreenErrors.Count > 0)
        {
            confidence = 0.93m;
            matchedCode = $"SCREEN_VALIDATION_{context.ActiveScreenErrors[0].RuleType}";
            AppendActiveScreenErrorsSection(sb, context, isEnglish);
        }

        if (isPastedValidationPrompt && context.ActiveScreenErrors.Count > 0)
        {
            sw.Stop();
            return new CopilotProviderReply(
                IsAvailable: true,
                ProviderKey: ProviderKey,
                ReplyText: sb.ToString().Trim(),
                ConfidenceScore: confidence,
                MatchedRuleOrTopicCode: matchedCode,
                LatencyMs: (int)sw.ElapsedMilliseconds
            );
        }

        // 3. Conocimiento curado por empresa / pantalla
        var matchedKnowledge = FindBestKnowledgeMatch(context.MatchingKnowledgeEntries, normRetrievalPrompt);
        if (matchedKnowledge != null)
        {
            matchedCode = matchedKnowledge.TopicCode;
            confidence = Math.Max(confidence, 0.92m);
            AppendKnowledgeSection(sb, matchedKnowledge, context.IncludeTechnicalReferences, isEnglish);
        }
        else if (context.ActiveScreenErrors.Count > 0 && context.MatchingKnowledgeEntries.Count > 0)
        {
            // Asegura incluir la guía oficial más relevante cuando hay errores activos
            var primaryKnowledge = context.MatchingKnowledgeEntries[0];
            AppendKnowledgeSection(sb, primaryKnowledge, context.IncludeTechnicalReferences, isEnglish);
        }

        // 3b. Consulta operativa en vivo cuando AllowRecordLevelLookup está habilitado
        if (context.AllowRecordLevelLookup && _operationalLookup != null && IsLiveRecordLookupIntent(normRetrievalPrompt))
        {
            var lookupSection = await TryBuildOperationalLookupSectionAsync(context, normRetrievalPrompt, isEnglish, cancellationToken);
            if (!string.IsNullOrWhiteSpace(lookupSection))
            {
                if (sb.Length > 0) sb.AppendLine();
                sb.AppendLine(lookupSection);
                matchedCode = "OPERATIONAL_RECORD_LOOKUP";
                confidence = Math.Max(confidence, 0.91m);
            }
        }

        // 4. Análisis semántico de la pregunta del usuario cuando no se respondió únicamente con errores/conocimiento
        if (context.ActiveScreenErrors.Count == 0 || matchedKnowledge == null)
        {
            var intentResult = TryHandleConversationalIntent(context, normPrompt, isEnglish);
            if (intentResult != null)
            {
                if (sb.Length > 0) sb.AppendLine();
                sb.Append(intentResult.Value.Body);
                matchedCode = context.ActiveScreenErrors.Count > 0 ? matchedCode : intentResult.Value.TopicCode;
                confidence = Math.Max(confidence, intentResult.Value.Confidence);
            }
            else if (sb.Length == 0)
            {
                var ragList = context.RagHits ?? Array.Empty<Vortex.Application.Features.ScreenControl.DTOs.RagChunkHitDto>();
                var activeRuleBest = ragList.FirstOrDefault(h =>
                    string.Equals(h.ScreenKey, context.ScreenKey, StringComparison.OrdinalIgnoreCase)
                    && (string.Equals(h.SourceType, "AUDITED_KNOWLEDGE", StringComparison.OrdinalIgnoreCase)
                        || string.Equals(h.SourceType, "BUSINESS_RULE", StringComparison.OrdinalIgnoreCase)));
                var crossScreenBest = activeRuleBest == null
                    ? ragList.FirstOrDefault(h => h.LexicalScore >= 0.50d && !string.Equals(h.ScreenKey, context.ScreenKey, StringComparison.OrdinalIgnoreCase))
                    : null;

                if (activeRuleBest != null)
                {
                    matchedCode = activeRuleBest.SourceKey;
                    confidence = 0.92m;
                    var ruleTitle = CleanHumanTitle(isEnglish ? activeRuleBest.TitleEn : activeRuleBest.TitleEs, isEnglish);
                    var ruleSummary = CleanHumanSummary(isEnglish ? activeRuleBest.ContentEn : activeRuleBest.ContentEs);
                    sb.AppendLine(context.IncludeTechnicalReferences
                        ? $"### {ruleTitle} ({activeRuleBest.SourceKey})"
                        : $"### {ruleTitle}");
                    sb.AppendLine(ruleSummary);
                }
                else if (crossScreenBest != null)
                {
                    matchedCode = "RAG_CROSS_SCREEN_ANSWER";
                    confidence = 0.90m;
                    var bestTitle = CleanHumanTitle(isEnglish ? crossScreenBest.TitleEn : crossScreenBest.TitleEs, isEnglish);
                    var bestSummary = CleanHumanSummary(isEnglish ? crossScreenBest.ContentEn : crossScreenBest.ContentEs);
                    sb.AppendLine($"### {bestTitle}");
                    sb.AppendLine(bestSummary);
                }
                else
                {
                    matchedCode = "SMART_SCREEN_OVERVIEW";
                    confidence = 0.85m;
                    AppendSmartFallbackOverview(sb, context, isEnglish);
                }
            }
        }

        // 5. Conocimiento recuperado vía RAG pre-filtrado y citas obligatorias (omitido en resumen autoritativo de permisos y errores de validación pegados)
        bool isPastedValidation = matchedCode.StartsWith("SCREEN_VALIDATION_", StringComparison.Ordinal)
            && CopilotPastedErrorParser.IsPastedValidationErrorPrompt(context.UserPrompt);
        if (!string.Equals(matchedCode, "USER_PERMISSIONS_SUMMARY", StringComparison.Ordinal) && !isPastedValidation)
        {
            AppendRagCitationsAndVisualActions(sb, context, isEnglish);
        }

        sw.Stop();
        return new CopilotProviderReply(
            IsAvailable: true,
            ProviderKey: ProviderKey,
            ReplyText: sb.ToString().Trim(),
            ConfidenceScore: confidence,
            MatchedRuleOrTopicCode: matchedCode,
            LatencyMs: (int)sw.ElapsedMilliseconds
        );
    }

    private static void AppendActiveScreenErrorsSection(StringBuilder sb, CopilotPromptContext context, bool isEnglish)
    {
        bool isPastedValidation = CopilotPastedErrorParser.IsPastedValidationErrorPrompt(context.UserPrompt);
        if (isPastedValidation)
        {
            sb.AppendLine(isEnglish
                ? $"### Validation Required on {context.ScreenTitle}"
                : $"### Validación pendiente en {context.ScreenTitle}");
            sb.AppendLine(isEnglish
                ? "This is a **form validation message**, not a server outage. Check the following fields before saving:"
                : "Este mensaje corresponde a una **validación de formulario**, no a una caída del servidor. Revisa los siguientes campos antes de guardar:");
        }
        else
        {
            sb.AppendLine(isEnglish ? $"### Active Validation Issues on {context.ScreenTitle}" : $"### Validaciones activas en {context.ScreenTitle}");
        }

        foreach (var issue in context.ActiveScreenErrors.Take(4))
        {
            var hint = string.IsNullOrWhiteSpace(issue.RemediationHint)
                ? ResolveFallbackHint(issue.RuleType, issue.FieldLabel, isEnglish)
                : issue.RemediationHint;
            var label = string.IsNullOrWhiteSpace(issue.FieldLabel) ? issue.FieldName : issue.FieldLabel;
            if (context.IncludeTechnicalReferences)
                sb.AppendLine($"- **{label}** (`{issue.FieldName}`): {issue.ErrorMessage} {hint}");
            else
                sb.AppendLine($"- **{label}:** {issue.ErrorMessage} {hint}");
        }
    }

    private static ScreenKnowledgeDto? FindBestKnowledgeMatch(IReadOnlyList<ScreenKnowledgeDto> entries, string normPrompt)
    {
        if (entries.Count == 0) return null;

        var tokens = normPrompt.Split(new[] { ' ', ',', '.', '?', '!', '¿', '¡', ':', ';' }, StringSplitOptions.RemoveEmptyEntries)
            .Where(t => t.Length >= 3)
            .ToArray();

        ScreenKnowledgeDto? best = null;
        int bestScore = 0;

        foreach (var entry in entries)
        {
            var haystack = NormalizeForMatch($"{entry.TopicCode} {entry.QuestionPattern} {entry.OfficialGuidanceEs} {entry.OfficialGuidanceEn}");
            int score = tokens.Count(t => haystack.Contains(t));
            if (score > bestScore)
            {
                bestScore = score;
                best = entry;
            }
        }

        return bestScore > 0 ? best : null;
    }

    private static void AppendKnowledgeSection(StringBuilder sb, ScreenKnowledgeDto k, bool includeTechnical, bool isEnglish)
    {
        if (sb.Length > 0) sb.AppendLine();
        string header = includeTechnical
            ? (isEnglish ? $"**Operational Guidance ({k.TopicCode}):**" : $"**Guía operativa ({k.TopicCode}):**")
            : (isEnglish ? "**Operational Guidance:**" : "**Guía operativa:**");
        sb.AppendLine(header);
        string guidance = !isEnglish && !string.IsNullOrWhiteSpace(k.OfficialGuidanceEs)
            ? k.OfficialGuidanceEs
            : k.OfficialGuidanceEn;
        sb.AppendLine(guidance);

        if (k.RequiredFieldsChecklist.Count > 0)
        {
            sb.AppendLine(isEnglish ? "Required fields:" : "Campos requeridos:");
            foreach (var f in k.RequiredFieldsChecklist.Take(5)) sb.AppendLine($"  - {f}");
        }
    }

    private static string ResolveFallbackHint(string? ruleType, string fieldLabel, bool isEnglish) =>
        (ruleType ?? string.Empty).ToUpperInvariant() switch
        {
            "RFC" => isEnglish ? "Verify 12 characters (company) or 13 characters (individual) without spaces." : "Verifica que tenga 12 caracteres (persona moral) o 13 (persona física), sin espacios ni guiones.",
            "CURP" => isEnglish ? "Verify all 18 alphanumeric characters." : "Verifica los 18 caracteres alfanuméricos de la CURP.",
            "POSTAL_CODE" or "ZIP" => isEnglish ? "Must be a valid 5-digit SAT postal code." : "Debe ser un código postal mexicano de 5 dígitos válido ante el SAT.",
            "ISO6346" => isEnglish ? "Format: 4 letters + 7 digits (e.g. CSQU3054383)." : "Formato esperado: 4 letras + 7 dígitos (ej. CSQU3054383).",
            "REQUIRED" => isEnglish ? $"Provide a valid value for {fieldLabel}." : $"Captura un valor válido en {fieldLabel}.",
            _ => isEnglish ? "Check field format rules." : "Revisa el formato esperado para este campo."
        };

    private static string NormalizeForMatch(string text)
    {
        if (string.IsNullOrWhiteSpace(text)) return string.Empty;
        var decomposed = text.ToLowerInvariant().Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder(decomposed.Length);
        foreach (var ch in decomposed)
            if (CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark) sb.Append(ch);
        return sb.ToString().Normalize(NormalizationForm.FormC);
    }

    private static bool IsLiveRecordLookupIntent(string normPrompt) =>
        MatchesAny(normPrompt,
            "lista", "listar", "list", "muestra", "mostrar", "show", "dame", "ver ",
            "busca", "buscar", "search", "consulta", "consultar", "query",
            "ultimos", "ultimas", "latest", "recent", "recientes", "registros", "records",
            "folios", "unidades", "ordenes", "facturas", "empleados", "operadores", "clientes", "tanques", "liquidaciones");

    private async Task<string?> TryBuildOperationalLookupSectionAsync(
        CopilotPromptContext context, string normPrompt, bool isEnglish, CancellationToken ct)
    {
        if (_operationalLookup == null) return null;
        string? domain = ResolveLookupDomain(normPrompt, context.ScreenKey);
        if (string.IsNullOrWhiteSpace(domain)) return null;

        var res = await _operationalLookup.QueryRecordsAsync(
            context.UserId, context.CompanyId, context.IsSuperAdmin,
            context.Roles ?? Array.Empty<string>(), new OperationalRecordLookupRequest(domain, MaxRows: 5), ct);
        if (!res.IsSuccess) return null;
        if (res.Value.Records.Count == 0)
            return isEnglish ? $"No active records found in `{domain}` for your company." : $"No se encontraron registros activos en `{domain}` para tu empresa.";

        var sb = new StringBuilder();
        sb.AppendLine(isEnglish ? $"**Live Operational Records ({domain}):**" : $"**Registros operativos en vivo ({domain}):**");
        foreach (var rec in res.Value.Records)
            sb.AppendLine($"- `{rec.Identifier}` — {rec.PrimaryLabel} [{rec.Status}]");
        return sb.ToString().Trim();
    }

    private static string? ResolveLookupDomain(string normPrompt, string screenKey)
    {
        if (MatchesAny(normPrompt, "unidad", "unidades", "tracto", "unit", "units", "placa")) return "units";
        if (MatchesAny(normPrompt, "asignacion", "despacho", "viaje", "assignment", "dispatch")) return "assignment_orders";
        if (MatchesAny(normPrompt, "taller", "orden de trabajo", "mantenimiento", "work order", "workshop")) return "work_orders";
        if (MatchesAny(normPrompt, "factura", "cfdi", "invoice", "timbr")) return "invoices";
        if (MatchesAny(normPrompt, "liquidacion", "liquidaciones", "settlement")) return "trip_settlements";
        if (MatchesAny(normPrompt, "empleado", "operador", "chofer", "employee", "driver")) return "employees";
        if (MatchesAny(normPrompt, "tanque", "diesel", "combustible", "tank", "fuel")) return "fuel_tanks";
        if (MatchesAny(normPrompt, "cliente", "clientes", "customer")) return "customers";
        string k = (screenKey ?? string.Empty).ToLowerInvariant();
        if (k.Contains("assignmentorder")) return "assignment_orders";
        if (k.Contains("unit")) return "units";
        if (k.Contains("workorder")) return "work_orders";
        if (k.Contains("invoice")) return "invoices";
        if (k.Contains("tripsettlement")) return "trip_settlements";
        if (k.Contains("employee")) return "employees";
        if (k.Contains("tank") || k.Contains("fuel")) return "fuel_tanks";
        return k.Contains("customer") ? "customers" : null;
    }
}
