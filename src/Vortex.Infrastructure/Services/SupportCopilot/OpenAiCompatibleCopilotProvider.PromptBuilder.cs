using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.ScreenControl;
using Vortex.Application.Features.SupportCopilot;

namespace Vortex.Infrastructure.Services.SupportCopilot;

public partial class OpenAiCompatibleCopilotProvider
{
    private async Task<IReadOnlyList<OperationalRecordItemDto>> TryPrefetchOperationalRecordsAsync(
        CopilotPromptContext context,
        CopilotOrchestrationPlan plan,
        CancellationToken ct)
    {
        if (plan.Intent != CopilotIntent.LiveDataQuery
            || !context.AllowRecordLevelLookup
            || _operationalLookup == null
            || HasSpecificRecordIdentifier(context.UserPrompt))
        {
            return Array.Empty<OperationalRecordItemDto>();
        }

        string? domain = CopilotOrchestrator.ResolveOperationalLookupDomain(context.UserPrompt, context.ScreenKey);
        if (string.IsNullOrWhiteSpace(domain))
            return Array.Empty<OperationalRecordItemDto>();

        try
        {
            var res = await _operationalLookup.QueryRecordsAsync(
                context.UserId,
                context.CompanyId,
                context.IsSuperAdmin,
                context.Roles ?? Array.Empty<string>(),
                new OperationalRecordLookupRequest(domain, MaxRows: 6),
                ct);
            return res.IsSuccess ? res.Value.Records : Array.Empty<OperationalRecordItemDto>();
        }
        catch (Exception ex)
        {
            _logger.LogDebug(ex, "Retrieve-first prefetch skipped for domain {Domain}.", domain);
            return Array.Empty<OperationalRecordItemDto>();
        }
    }

    private List<object> BuildInitialMessages(
        CopilotPromptContext context,
        CopilotOrchestrationPlan plan,
        IReadOnlyList<OperationalRecordItemDto> prefetchedRecords,
        bool isEnglish)
    {
        string baseTemplate = SanitizeSystemPromptLanguage(context.SystemPromptTemplate);
        string languageDirective = isEnglish
            ? "\nIMPORTANT: Respond strictly in English using end-user product language (screens, fields, and buttons only). Be concise (at most 4 short bullet points) and finish every sentence completely. Never mention database tables, SQL, commands, code blocks, internal function names, bracket tags, or architecture jargon. When the user pastes a form validation message (even if labeled ERR-500), explain which fields need a valid selection/value rather than claiming a server outage. Only describe permissions if explicitly asked, listing ONLY granted permissions. If the verified sources do not answer the question, state honestly that you did not find a matching policy or rule for that request."
            : "\nIMPORTANTE: Responde estrictamente en español usando lenguaje de usuario final (solo pantallas, campos y botones). Sé conciso (máximo 4 viñetas cortas) y termina siempre cada oración. Nunca menciones tablas de base de datos, SQL, comandos, bloques de código, nombres internos de funciones, etiquetas entre corchetes ni jerga técnica. Si el usuario pega un error de validación de formulario (aunque traiga la etiqueta ERR-500), explica qué campos requieren valor o selección válida sin tratarlo como caída del servidor. Solo habla de permisos si el usuario lo pregunta explícitamente, listando ÚNICAMENTE los otorgados. Si las fuentes verificadas no responden la pregunta, di con claridad que no encontraste una política o regla para esa consulta.";

        var messages = new List<object>
        {
            new { role = "system", content = baseTemplate + languageDirective }
        };

        if (context.ConversationHistory is { Count: > 0 })
        {
            foreach (var turn in context.ConversationHistory.TakeLast(8))
            {
                if (string.IsNullOrWhiteSpace(turn.Content)) continue;
                string safeTurn = RedactIfAvailable(turn.Content);
                string role = string.Equals(turn.Role, "assistant", StringComparison.OrdinalIgnoreCase)
                    ? "assistant"
                    : "user";
                messages.Add(new { role, content = safeTurn });
            }
        }

        string safePrompt = RedactIfAvailable(context.UserPrompt);
        var hits = context.RagHits ?? Array.Empty<Vortex.Application.Features.ScreenControl.DTOs.RagChunkHitDto>();
        string ragSummary = string.Join("\n", hits.Take(4).Select(h =>
        {
            string rawContent = isEnglish ? h.ContentEn : h.ContentEs;
            string safeContent = RedactIfAvailable(StripUiActionTags(rawContent));
            string label = StripUiActionTags(FormatCitationLabelForPrompt(h.CitationLabel, context.IncludeTechnicalReferences, isEnglish));
            return string.IsNullOrWhiteSpace(label)
                ? $"- {safeContent}"
                : $"- {label}: {safeContent}";
        }));

        var sb = new StringBuilder();
        sb.AppendLine(context.IncludeTechnicalReferences
            ? (isEnglish ? $"Screen: {context.ScreenKey} ({context.ScreenTitle})" : $"Pantalla: {context.ScreenKey} ({context.ScreenTitle})")
            : (isEnglish ? $"Screen: {context.ScreenTitle}" : $"Pantalla: {context.ScreenTitle}"));
        sb.AppendLine(isEnglish ? $"Question: {safePrompt}" : $"Consulta del usuario: {safePrompt}");

        if (context.ActiveScreenErrors.Count > 0)
        {
            sb.AppendLine(isEnglish ? "Active Issues:" : "Errores activos:");
            foreach (var err in context.ActiveScreenErrors.Take(4))
            {
                string fieldDisplay = context.IncludeTechnicalReferences
                    ? $"{err.FieldLabel} ({err.FieldName})"
                    : err.FieldLabel;
                sb.AppendLine($"- {fieldDisplay}: {RedactIfAvailable(err.ErrorMessage)}");
            }
        }

        if (context.LiveSnapshot != null)
        {
            var snap = context.LiveSnapshot;
            if (!string.IsNullOrWhiteSpace(snap.ActiveTab)
                || !string.IsNullOrWhiteSpace(snap.SelectedEntityLabel)
                || (snap.MissingRequiredFields?.Count ?? 0) > 0
                || (snap.ActiveFiltersSummary?.Count ?? 0) > 0)
            {
                sb.AppendLine(isEnglish ? "Current Screen State:" : "Estado actual de la pantalla:");
                if (!string.IsNullOrWhiteSpace(snap.ActiveTab))
                    sb.AppendLine($"- {(isEnglish ? "Active tab" : "Pestaña activa")}: {RedactIfAvailable(snap.ActiveTab)}");
                if (!string.IsNullOrWhiteSpace(snap.SelectedEntityLabel))
                    sb.AppendLine($"- {(isEnglish ? "Selected record" : "Registro seleccionado")}: {RedactIfAvailable(snap.SelectedEntityLabel)}");
                if (snap.MissingRequiredFields is { Count: > 0 })
                    sb.AppendLine($"- {(isEnglish ? "Missing required fields" : "Campos obligatorios pendientes")}: {string.Join(", ", snap.MissingRequiredFields.Take(8).Select(RedactIfAvailable))}");
                if (snap.ActiveFiltersSummary is { Count: > 0 })
                {
                    var filters = string.Join(", ", snap.ActiveFiltersSummary.Take(6).Select(kv => $"{kv.Key}={RedactIfAvailable(kv.Value)}"));
                    sb.AppendLine($"- {(isEnglish ? "Active filters" : "Filtros activos")}: {filters}");
                }
            }
        }

        if (plan.Intent == CopilotIntent.ScreenHowTo && context.ScreenMetadata != null)
        {
            var steps = isEnglish ? context.ScreenMetadata.WorkflowStepsEn : context.ScreenMetadata.WorkflowStepsEs;
            if (steps.Count > 0)
            {
                sb.AppendLine(isEnglish ? "Screen Steps:" : "Pasos de la pantalla:");
                foreach (var step in steps.Take(5))
                    sb.AppendLine(step);
            }
        }

        if (context.LiveOperationalMetrics is { Count: > 0 }
            && plan.Intent is CopilotIntent.LiveDataQuery or CopilotIntent.ScreenHowTo)
        {
            sb.AppendLine(isEnglish ? "Live Metrics (authoritative exact counts for this company — cite the exact number):" : "Datos en vivo (conteos exactos autorizados de esta empresa — cita el número exacto):");
            foreach (var m in context.LiveOperationalMetrics.Take(4))
            {
                sb.AppendLine($"- {(isEnglish ? m.LabelEn : m.LabelEs)}: {m.ValueText}");
            }
        }

        if (context.ActiveUserPermissions is { Count: > 0 } && plan.IncludePermissionsInPrompt)
        {
            sb.AppendLine(isEnglish
                ? "Granted Permissions (list ONLY these):"
                : "Permisos otorgados (lista ÚNICAMENTE estos):");
            foreach (var perm in context.ActiveUserPermissions)
            {
                sb.AppendLine($"- {perm}");
            }
        }

        if (prefetchedRecords.Count > 0)
        {
            sb.AppendLine(isEnglish
                ? "Verified Live Records (list these records directly with code, description, and status):"
                : "Registros operativos verificados (lista directamente estos registros con su código, descripción y estatus):");
            foreach (var rec in prefetchedRecords)
                sb.AppendLine($"- {rec.Identifier}: {rec.PrimaryLabel} ({rec.Status})");
        }
        else
        {
            sb.AppendLine(isEnglish ? "Verified Sources:" : "Fuentes verificadas:");
            sb.Append(string.IsNullOrWhiteSpace(ragSummary)
                ? (isEnglish ? "(None matched.)" : "(Ninguna coincidió.)")
                : ragSummary);
        }

        messages.Add(new { role = "user", content = sb.ToString() });
        return messages;
    }

    private static string SanitizeSystemPromptLanguage(string? template)
    {
        if (string.IsNullOrWhiteSpace(template)) return string.Empty;
        return template
            .Replace("accurately in English.", "accurately in the active user language.", StringComparison.OrdinalIgnoreCase)
            .Replace("in English.", "in the active user language.", StringComparison.OrdinalIgnoreCase)
            .Replace("en español.", "in the active user language.", StringComparison.OrdinalIgnoreCase);
    }

    private static string StripUiActionTags(string text)
    {
        if (string.IsNullOrWhiteSpace(text) || !text.Contains("[[UI_", StringComparison.OrdinalIgnoreCase))
            return text;
        int idx;
        string current = text;
        while ((idx = current.IndexOf("[[UI_", StringComparison.OrdinalIgnoreCase)) >= 0)
        {
            int end = current.IndexOf("]]", idx, StringComparison.Ordinal);
            if (end < 0) break;
            current = current.Remove(idx, (end + 2) - idx);
        }
        return current.Trim();
    }

    private static bool HasSpecificRecordIdentifier(string? prompt) =>
        !string.IsNullOrWhiteSpace(prompt)
        && System.Text.RegularExpressions.Regex.IsMatch(prompt, @"\b[A-Za-z]{2,8}-\d{2,}\b");

    private static string FormatCitationLabelForPrompt(string? label, bool includeTechnicalReferences, bool isEnglish)
    {
        if (string.IsNullOrWhiteSpace(label)) return isEnglish ? "Guide" : "Guía";
        if (includeTechnicalReferences) return label;
        string clean = label;
        foreach (var prefix in new[] { "Regla Global · ", "Regla Empresa ", "Campo · ", "Manifiesto · ", "Base Auditada · ", "Guía Visual · " })
        {
            if (clean.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            {
                clean = clean[prefix.Length..].Trim();
            }
        }
        return clean.Contains('_') && clean == clean.ToUpperInvariant()
            ? (isEnglish ? "Policy" : "Política")
            : clean;
    }
}
