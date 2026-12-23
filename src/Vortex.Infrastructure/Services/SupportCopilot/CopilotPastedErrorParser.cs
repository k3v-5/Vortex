using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Vortex.Application.Features.SupportCopilot;

namespace Vortex.Infrastructure.Services.SupportCopilot;

/// <summary>
/// Parses user-pasted validation or UI error banners into structured ScreenFieldIssueDto entries
/// and decides when operational tool calling should be attached to LLM requests.
/// </summary>
public static class CopilotPastedErrorParser
{
    private static readonly Regex ErrorCodeTagRegex = new(
        @"\[(?:ERR|VAL)-[A-Z0-9_-]+\]",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static readonly Regex ValidationSignalRegex = new(
        @"(es\s+obligatori[oa]|son\s+obligatori[oa]s|campo\s+requerido|must\s+be\s+greater\s+than|is\s+required|no\s+puede\s+estar\s+vac[ií]o|debe\s+ser\s+mayor|fecha\s+.*\s+incorrecta|formato\s+inv[aá]lido)",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static readonly Regex PastedErrorHeaderRegex = new(
        @"(tengo\s+este\s+error|me\s+sale\s+este\s+error|error\s+al\s+(registrar|guardar|crear|actualizar|eliminar)|\[(?:ERR|VAL)-[A-Z0-9_-]+\])",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static readonly Regex LiveLookupIntentRegex = new(
        @"\b(lista|listar|list|muestra|mostrar|show|dame\s+los|dame\s+las|busca|buscar|search|consulta\s+los|consultar\s+los|ultimos|ultimas|latest|recent|recientes|folios?|unidades\s+disponibles|ordenes\s+abiertas|facturas\s+recientes|liquidaciones)\b",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    public static bool IsPastedValidationErrorPrompt(string? prompt)
    {
        if (string.IsNullOrWhiteSpace(prompt)) return false;
        return ValidationSignalRegex.IsMatch(prompt)
            || (PastedErrorHeaderRegex.IsMatch(prompt) && prompt.Contains(':'));
    }

    public static bool ShouldAttachOperationalTools(CopilotPromptContext context)
    {
        if (context.ActiveScreenErrors.Count > 0) return false;
        string prompt = context.UserPrompt ?? string.Empty;
        if (string.IsNullOrWhiteSpace(prompt)) return false;
        if (IsPastedValidationErrorPrompt(prompt)) return false;

        string lower = prompt.ToLowerInvariant();
        if (lower.Contains("permiso") || lower.Contains("permission")
            || lower.Contains("mis accesos") || lower.Contains("my access")
            || lower.Contains("mi rol") || lower.Contains("my role"))
        {
            return false;
        }

        return LiveLookupIntentRegex.IsMatch(prompt);
    }

    public static bool ShouldIncludePermissionsInLlmPrompt(CopilotPromptContext context)
    {
        if (context.ActiveScreenErrors.Count > 0) return false;
        string prompt = context.UserPrompt ?? string.Empty;
        if (IsPastedValidationErrorPrompt(prompt)) return false;
        string lower = prompt.ToLowerInvariant();
        return lower.Contains("permiso") || lower.Contains("permission")
            || lower.Contains("acceso") || lower.Contains("access")
            || lower.Contains("rol") || lower.Contains("role")
            || lower.Contains("puedo crear") || lower.Contains("puedo editar") || lower.Contains("puedo eliminar")
            || lower.Contains("can i ");
    }

    public static IReadOnlyList<ScreenFieldIssueDto> Parse(string? prompt, string? language = "es")
    {
        if (string.IsNullOrWhiteSpace(prompt))
            return Array.Empty<ScreenFieldIssueDto>();

        if (!IsPastedValidationErrorPrompt(prompt))
            return Array.Empty<ScreenFieldIssueDto>();

        bool isEnglish = string.Equals(language, "en", StringComparison.OrdinalIgnoreCase);

        // Focus on the segment after the last colon if the user pasted a wrapper like "Error al registrar X: A.; B."
        string candidate = prompt;
        int lastColon = candidate.LastIndexOf(':');
        if (lastColon >= 0 && lastColon + 1 < candidate.Length)
        {
            string afterColon = candidate[(lastColon + 1)..];
            if (ValidationSignalRegex.IsMatch(afterColon))
            {
                candidate = afterColon;
            }
        }

        var parts = candidate
            .Split(new[] { ';', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries)
            .Select(p => ErrorCodeTagRegex.Replace(p, string.Empty).Trim().Trim('.'))
            .Where(p => p.Length >= 5 && ValidationSignalRegex.IsMatch(p))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Take(6)
            .ToList();

        if (parts.Count == 0 && ValidationSignalRegex.IsMatch(prompt))
        {
            string cleaned = ErrorCodeTagRegex.Replace(prompt, string.Empty).Trim();
            parts.Add(cleaned.Length > 180 ? cleaned[..180] : cleaned);
        }

        var issues = new List<ScreenFieldIssueDto>(parts.Count);
        foreach (var clause in parts)
        {
            string label = ExtractFieldLabel(clause, isEnglish);
            string ruleType = ResolveRuleType(clause);
            string hint = BuildUserFriendlyHint(label, clause, isEnglish);

            issues.Add(new ScreenFieldIssueDto(
                FieldName: ToFieldKey(label),
                FieldLabel: label,
                RuleType: ruleType,
                ErrorCode: "VAL-400",
                Severity: "ERROR",
                ErrorMessage: clause.EndsWith('.') ? clause : clause + ".",
                RemediationHint: hint));
        }

        return issues;
    }

    private static string ExtractFieldLabel(string clause, bool isEnglish)
    {
        string normalized = clause.Trim().TrimEnd('.');
        normalized = Regex.Replace(normalized, @"^(el|la|los|las|the)\s+", string.Empty, RegexOptions.IgnoreCase);
        normalized = Regex.Replace(
            normalized,
            @"\s+(es\s+obligatori[oa]|son\s+obligatori[oa]s|es\s+requerid[oa]|debe\s+ser\s+.*|no\s+puede\s+.*|is\s+required|must\s+be\s+.*)$",
            string.Empty,
            RegexOptions.IgnoreCase).Trim();

        if (string.IsNullOrWhiteSpace(normalized))
            return isEnglish ? "Required field" : "Campo obligatorio";

        return char.ToUpperInvariant(normalized[0]) + normalized[1..];
    }

    private static string ResolveRuleType(string clause)
    {
        string lower = clause.ToLowerInvariant();
        if (lower.Contains("obligatori") || lower.Contains("required")) return "REQUIRED";
        if (lower.Contains("fecha") || lower.Contains("date")) return "DATE_FORMAT";
        if (lower.Contains("mayor") || lower.Contains("greater")) return "RANGE";
        return "VALIDATION";
    }

    private static string BuildUserFriendlyHint(string label, string clause, bool isEnglish)
    {
        string lower = clause.ToLowerInvariant();
        bool isCatalogEntity = lower.Contains("unidad") || lower.Contains("tracto")
            || lower.Contains("operador") || lower.Contains("chofer") || lower.Contains("remolque")
            || lower.Contains("trabajador") || lower.Contains("amarrador") || lower.Contains("taller")
            || lower.Contains("cliente") || lower.Contains("unit") || lower.Contains("driver")
            || lower.Contains("operator") || lower.Contains("customer");

        if (isCatalogEntity)
        {
            return isEnglish
                ? $"Select a valid registered record for «{label}» from the catalog picker. Typing free text alone does not link the required internal record."
                : $"Selecciona un registro existente en «{label}» usando el selector del catálogo. Si el formulario solo muestra texto libre y no te deja elegir de una lista, repórtalo a soporte para habilitar el selector en esa pantalla.";
        }

        return isEnglish
            ? $"Verify and complete «{label}» with a valid value before saving again."
            : $"Verifica y captura un valor válido en «{label}» antes de volver a guardar.";
    }

    private static string ToFieldKey(string label)
    {
        string slug = Regex.Replace(label.ToLowerInvariant(), @"[^a-z0-9]+", "_").Trim('_');
        return string.IsNullOrWhiteSpace(slug) ? "field" : slug;
    }
}
