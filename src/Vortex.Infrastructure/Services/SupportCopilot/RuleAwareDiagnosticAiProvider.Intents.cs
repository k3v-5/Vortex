using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Vortex.Application.Features.SupportCopilot;

namespace Vortex.Infrastructure.Services.SupportCopilot;

public partial class RuleAwareDiagnosticAiProvider
{
    private readonly record struct IntentReply(string TopicCode, string Body, decimal Confidence);

    private static IntentReply? TryHandleConversationalIntent(CopilotPromptContext context, string normPrompt, bool isEnglish)
    {
        // A. Navegación / búsqueda de módulos
        if (MatchesAny(normPrompt, "ir a", "abrir", "donde esta", "llevame", "navegar", "buscar modulo", "otra pantalla", "go to", "open module", "where is"))
        {
            return BuildNavigationReply(context, normPrompt, isEnglish);
        }

        // B. Permisos y alcances del usuario en el módulo (evaluado antes que métricas para evitar colisión con "tengo")
        if (MatchesAny(normPrompt, "permiso", "puedo crear", "puedo eliminar", "puedo editar", "autorizado", "acceso", "mis accesos", "mi rol", "permission", "my access", "my role", "can i"))
        {
            return BuildPermissionsReply(context, isEnglish);
        }

        // C. Resumen operativo y métricas reales en tiempo real
        if (MatchesAny(normPrompt, "cuanto", "cuanta", "cuantos", "cuantas", "tengo", "tenemos", "existen", "resumen", "indicador", "pendiente", "estadistic", "metric", "datos de hoy", "total", "hay en", "summary", "how many", "count", "stats"))
        {
            return BuildLiveMetricsReply(context, normPrompt, isEnglish);
        }

        // D. Políticas y reglas de negocio de la empresa
        if (MatchesAny(normPrompt, "politica", "regla", "norma", "empresa hermana", "hermanas", "perfil operativo", "policy", "rules"))
        {
            return BuildPoliciesReply(context, isEnglish);
        }

        // E. Dudas de formato fiscal/operativo (RFC, CURP, CP, CLABE, ISO, UUID, Carta Porte)
        if (MatchesAny(normPrompt, "rfc", "curp", "codigo postal", "clabe", "iso6346", "contenedor", "uuid", "nss", "carta porte", "cfdi", "sat"))
        {
            return BuildFormatHelpReply(normPrompt, isEnglish);
        }

        // F. ¿Cómo funciona / qué hace / guía paso a paso esta pantalla?
        if (MatchesAny(normPrompt, "como funciona", "que hace", "que se supone", "para que sirve", "guia", "pasos", "como se usa", "ayuda", "explica", "workflow", "how does", "what does", "guide"))
        {
            return BuildScreenGuideReply(context, isEnglish);
        }

        return null;
    }

    private static IntentReply BuildScreenGuideReply(CopilotPromptContext context, bool isEnglish)
    {
        var meta = context.ScreenMetadata;
        var sb = new StringBuilder();

        if (meta != null)
        {
            sb.AppendLine(isEnglish
                ? $"### {meta.DisplayTitleEn} ({meta.Domain})"
                : $"### {meta.DisplayTitleEs}");
            sb.AppendLine(isEnglish ? meta.PurposeSummaryEn : meta.PurposeSummaryEs);

            var steps = isEnglish ? meta.WorkflowStepsEn : meta.WorkflowStepsEs;
            if (steps.Count > 0)
            {
                sb.AppendLine();
                sb.AppendLine(isEnglish ? "**Recommended workflow:**" : "**Flujo recomendado de uso:**");
                foreach (var step in steps)
                {
                    sb.AppendLine(step);
                }
            }
        }
        else
        {
            sb.AppendLine(isEnglish
                ? $"In **{context.ScreenTitle}**, you can filter records, inspect details, create or update entries according to your permissions, and export results."
                : $"En **{context.ScreenTitle}** puedes consultar registros con filtros, crear o actualizar movimientos según tus permisos y exportar información operativa.");
        }

        if (context.LiveOperationalMetrics is { Count: > 0 })
        {
            sb.AppendLine();
            sb.AppendLine(isEnglish ? "**Current company snapshot:**" : "**Situación actual en tu empresa:**");
            foreach (var m in context.LiveOperationalMetrics)
            {
                sb.AppendLine($"- {(isEnglish ? m.LabelEn : m.LabelEs)}: **{m.ValueText}**");
            }
        }

        return new IntentReply("SCREEN_OPERATIONAL_GUIDE", sb.ToString().Trim(), 0.92m);
    }

    private static IntentReply BuildLiveMetricsReply(CopilotPromptContext context, string normPrompt, bool isEnglish)
    {
        var sb = new StringBuilder();
        var title = isEnglish ? (context.ScreenMetadata?.DisplayTitleEn ?? context.ScreenTitle) : (context.ScreenMetadata?.DisplayTitleEs ?? context.ScreenTitle);

        var matchedMetric = (context.LiveOperationalMetrics ?? Array.Empty<CopilotOperationalMetricDto>())
            .FirstOrDefault(m =>
            {
                var hay = NormalizeForMatch($"{m.LabelEs} {m.LabelEn}");
                return normPrompt.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                    .Any(w => w.Length >= 5 && (hay.Contains(w) || hay.Contains(w.TrimEnd('s'))));
            });

        if (matchedMetric != null)
        {
            var label = isEnglish ? matchedMetric.LabelEn : matchedMetric.LabelEs;
            sb.AppendLine(isEnglish
                ? $"### {label}: **{matchedMetric.ValueText}**"
                : $"### {label}: **{matchedMetric.ValueText}**");
            sb.AppendLine(isEnglish
                ? $"Your company currently has **{matchedMetric.ValueText}** {label.ToLowerInvariant()}."
                : $"Tu empresa cuenta actualmente con **{matchedMetric.ValueText}** en **{label.ToLowerInvariant()}**.");
            sb.AppendLine();
        }
        else
        {
            sb.AppendLine(isEnglish ? $"### Live Operational Summary — {title}" : $"### Resumen operativo en vivo — {title}");
        }

        if (context.LiveOperationalMetrics is { Count: > 0 })
        {
            foreach (var m in context.LiveOperationalMetrics)
            {
                sb.AppendLine($"- {(isEnglish ? m.LabelEn : m.LabelEs)}: **{m.ValueText}**");
            }
        }
        else
        {
            sb.AppendLine(isEnglish
                ? "No real-time counters are currently linked to this module."
                : "No hay contadores en tiempo real vinculados directamente a esta vista.");
        }

        if (context.TenantBusinessRules.Count > 0)
        {
            sb.AppendLine();
            sb.AppendLine(isEnglish ? "**Active company parameters:**" : "**Parámetros activos de tu empresa:**");
            foreach (var rule in context.TenantBusinessRules.Take(3))
            {
                sb.AppendLine($"- {FormatFriendlyRule(rule, isEnglish)}");
            }
        }

        return new IntentReply("LIVE_OPERATIONAL_METRICS", sb.ToString().Trim(), 0.91m);
    }

    private static IntentReply BuildPermissionsReply(CopilotPromptContext context, bool isEnglish)
    {
        var sb = new StringBuilder();
        sb.AppendLine(isEnglish
            ? $"### Active Permissions for `{context.Username}`"
            : $"### Permisos activos de `{context.Username}`");

        if (context.ActiveUserPermissions.Count > 0)
        {
            foreach (var perm in context.ActiveUserPermissions)
            {
                sb.AppendLine($"- {perm}");
            }
        }
        else
        {
            sb.AppendLine(isEnglish
                ? "You do not currently have granted permissions listed for this company."
                : "Actualmente no tienes permisos asignados en esta empresa.");
        }

        return new IntentReply("USER_PERMISSIONS_SUMMARY", sb.ToString().Trim(), 0.90m);
    }

    private static IntentReply BuildPoliciesReply(CopilotPromptContext context, bool isEnglish)
    {
        var sb = new StringBuilder();
        sb.AppendLine(isEnglish ? "### Active Company Policies & Rules" : "### Políticas y reglas vigentes en tu empresa");

        if (context.TenantBusinessRules.Count == 0)
        {
            sb.AppendLine(isEnglish
                ? "Your company uses the standard ERP operational configuration with no custom overrides."
                : "Tu empresa opera con las políticas estándar del ERP sin restricciones adicionales personalizadas.");
        }
        else
        {
            foreach (var rule in context.TenantBusinessRules)
            {
                sb.AppendLine($"- {FormatFriendlyRule(rule, isEnglish)}");
            }
        }

        return new IntentReply("TENANT_POLICIES_EXPLAINED", sb.ToString().Trim(), 0.91m);
    }

    private static IntentReply BuildNavigationReply(CopilotPromptContext context, string normPrompt, bool isEnglish)
    {
        var modules = context.AvailableModules ?? Array.Empty<CopilotNavigationSuggestionDto>();
        var tokens = normPrompt.Split(new[] { ' ', ',', '.', '?' }, StringSplitOptions.RemoveEmptyEntries)
            .Where(t => t.Length >= 3 && t is not ("abrir" or "ir" or "donde" or "esta" or "buscar" or "modulo" or "pantalla" or "open" or "find"))
            .ToArray();

        var matches = modules
            .Select(m => new
            {
                Module = m,
                Score = tokens.Count(t => NormalizeForMatch($"{m.TitleEs} {m.TitleEn} {m.Domain} {m.RouteKey}").Contains(t))
            })
            .Where(x => tokens.Length == 0 || x.Score > 0)
            .OrderByDescending(x => x.Score)
            .Take(4)
            .Select(x => x.Module)
            .ToList();

        if (matches.Count == 0)
            matches = modules.Take(4).ToList();

        var sb = new StringBuilder();
        sb.AppendLine(isEnglish
            ? "Here are the modules you can open directly:"
            : "Estos son los módulos disponibles a los que puedes ir directamente:");

        foreach (var m in matches)
        {
            var title = isEnglish ? m.TitleEn : m.TitleEs;
            sb.AppendLine($"[[NAV:{m.RouteKey}|{title}]]");
        }

        return new IntentReply("MODULE_NAVIGATION_SUGGESTION", sb.ToString().Trim(), 0.90m);
    }

    private static IntentReply BuildFormatHelpReply(string normPrompt, bool isEnglish)
    {
        var sb = new StringBuilder();
        sb.AppendLine(isEnglish ? "### Format & Fiscal Validation Reference" : "### Guía rápida de formatos y validaciones");

        if (normPrompt.Contains("rfc"))
            sb.AppendLine(isEnglish ? "- **RFC:** 12 characters for legal entities, 13 for individuals, uppercase alphanumeric without spaces." : "- **RFC (SAT):** 12 caracteres para persona moral o 13 para persona física, en mayúsculas y sin espacios ni guiones.");
        if (normPrompt.Contains("curp"))
            sb.AppendLine(isEnglish ? "- **CURP:** Exactly 18 alphanumeric characters." : "- **CURP:** Exactamente 18 caracteres alfanuméricos válidos.");
        if (normPrompt.Contains("postal"))
            sb.AppendLine(isEnglish ? "- **Postal Code:** 5 numeric digits registered in the SAT catalog." : "- **Código Postal:** 5 dígitos numéricos reconocidos en el catálogo del SAT (requerido en CFDI 4.0 y Carta Porte).");
        if (normPrompt.Contains("clabe"))
            sb.AppendLine(isEnglish ? "- **Bank CLABE:** Exactly 18 numeric digits." : "- **CLABE Interbancaria:** Exactamente 18 dígitos numéricos.");
        if (normPrompt.Contains("iso") || normPrompt.Contains("contenedor"))
            sb.AppendLine(isEnglish ? "- **ISO-6346 Container:** 4 uppercase letters + 7 digits (e.g. `CSQU3054383`)." : "- **Contenedor ISO-6346:** 4 letras en mayúscula seguidas de 7 dígitos (ej. `CSQU3054383`).");
        if (normPrompt.Contains("uuid"))
            sb.AppendLine(isEnglish ? "- **Fiscal UUID:** 36-character hexadecimal identifier (`8-4-4-4-12`)." : "- **UUID Fiscal:** Folio fiscal de 36 caracteres hexadecimales con guiones (`8-4-4-4-12`).");
        if (normPrompt.Contains("nss"))
            sb.AppendLine(isEnglish ? "- **NSS:** Exactly 11 numeric digits." : "- **NSS (IMSS):** Exactamente 11 dígitos numéricos.");
        if (normPrompt.Contains("cfdi") || normPrompt.Contains("carta porte") || normPrompt.Contains("sat"))
            sb.AppendLine(isEnglish ? "- **CFDI 4.0 / Carta Porte 3.1:** Ensure customer RFC, tax regime, postal code, unit weight/plate, and driver license match active catalogs before stamping." : "- **CFDI 4.0 / Carta Porte 3.1:** Verifica que receptor, régimen fiscal, código postal, placas/permiso SCT de la unidad y licencia del operador estén completos antes de timbrar.");

        return new IntentReply("VALIDATION_FORMAT_HELP", sb.ToString().Trim(), 0.90m);
    }

    private static void AppendSmartFallbackOverview(StringBuilder sb, CopilotPromptContext context, bool isEnglish)
    {
        var meta = context.ScreenMetadata;
        var title = isEnglish ? (meta?.DisplayTitleEn ?? context.ScreenTitle) : (meta?.DisplayTitleEs ?? context.ScreenTitle);

        sb.AppendLine(isEnglish
            ? $"### Assistant for {title}"
            : $"### Asistente en {title}");

        if (meta != null)
        {
            sb.AppendLine(isEnglish ? meta.PurposeSummaryEn : meta.PurposeSummaryEs);
        }

        if (context.LiveOperationalMetrics is { Count: > 0 })
        {
            sb.AppendLine();
            sb.AppendLine(isEnglish ? "**Current module status:**" : "**Resumen actual del módulo:**");
            foreach (var m in context.LiveOperationalMetrics.Take(3))
            {
                sb.AppendLine($"- {(isEnglish ? m.LabelEn : m.LabelEs)}: **{m.ValueText}**");
            }
        }

        sb.AppendLine();
        sb.AppendLine(isEnglish
            ? "Ask me specifically about **how to use this screen**, **live counts**, **your permissions**, **company policies**, or **open another module** (e.g. *open billing*)."
            : "Puedes preguntarme específicamente: **\"¿Cómo funciona esta pantalla?\"**, **\"Dame un resumen de datos\"**, **\"¿Qué permisos tengo?\"**, **\"¿Qué políticas aplican?\"** o **\"Ir a facturación / taller / liquidaciones\"**.");
    }

    private static string FormatFriendlyRule(string rawRule, bool isEnglish)
    {
        if (rawRule.Contains("SisterCompanyExclusions", StringComparison.OrdinalIgnoreCase))
        {
            var val = rawRule.Split(':').Skip(1).FirstOrDefault()?.Split('—').FirstOrDefault()?.Trim() ?? "";
            return isEnglish
                ? $"**Treasury sister company exclusions:** Excluded IDs `{val}` in consolidated inter-company reports."
                : $"**Exclusiones de empresas hermanas en Tesorería:** IDs excluidos `{val}` en reportes consolidados entre filiales.";
        }
        if (rawRule.Contains("OperationalProfile", StringComparison.OrdinalIgnoreCase))
        {
            var val = rawRule.Split(':').Skip(1).FirstOrDefault()?.Split('—').FirstOrDefault()?.Trim() ?? (isEnglish ? "STANDARD" : "ESTÁNDAR");
            return isEnglish
                ? $"**Company operational profile:** `{val}`."
                : $"**Perfil operativo de la empresa:** `{val}`.";
        }
        return rawRule;
    }

    private static bool MatchesAny(string normalizedPrompt, params string[] terms) =>
        terms.Any(t => normalizedPrompt.Contains(t, StringComparison.OrdinalIgnoreCase));
}
