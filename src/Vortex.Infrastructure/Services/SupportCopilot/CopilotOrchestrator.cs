using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Vortex.Application.Features.ScreenControl;
using Vortex.Application.Features.ScreenControl.DTOs;
using Vortex.Application.Features.SupportCopilot;

namespace Vortex.Infrastructure.Services.SupportCopilot;

/// <summary>
/// Deterministic intent classifier, MCP tool planner, and verified UI-action injector.
/// Routes every request to the exact tools and retrieval scope needed so smaller LLMs
/// never guess what to call or leak unauthorized modules.
/// </summary>
public static class CopilotOrchestrator
{
    private static readonly string[] EscalationTriggers =
    [
        "humano", "human", "ejecutivo", "executive", "soporte tecnico", "soporte técnico",
        "support team", "agente", "agent", "persona real", "real person",
        "escalate", "escalar", "transfer", "transferir", "levantar ticket"
    ];

    private static readonly string[] PermissionTriggers =
    [
        "permiso", "permission", "mis accesos", "my access", "mi rol", "my role",
        "mis privilegios", "my privileges", "que puedo hacer", "what can i do",
        "puedo crear", "puedo editar", "puedo eliminar", "puedo borrar", "puedo exportar", "puedo ejecutar",
        "can i create", "can i edit", "can i delete", "can i export", "can i execute"
    ];

    private static readonly string[] PolicyTriggers =
    [
        "politica", "regla", "norma", "empresa hermana", "perfil operativo",
        "policy", "policies", "business rule", "rules", "rule", "validacion de negocio"
    ];

    private static readonly string[] ScreenHowToTriggers =
    [
        "como funciona", "como uso", "como se usa", "como registro", "como crear",
        "como hago", "que hace", "para que sirve", "guia", "pasos", "esta pantalla",
        "este modulo", "antes de registrar", "how does", "how do i", "what does",
        "step by step", "this screen", "guide", "workflow"
    ];

    private static readonly string[] LiveLookupTriggers =
    [
        "lista", "listar", "list", "muestra", "mostrar", "show me", "show ",
        "dame los", "dame las", "busca", "buscar", "search", "folios", "ultimos",
        "ultimas", "latest", "recent", "recientes", "ordenes abiertas", "bitacoras",
        "facturas recientes", "unidades disponibles", "tanques", "llantas", "movimientos",
        "cuantos", "cuantas", "cantidad", "total de", "totales", "resumen en vivo",
        "how many", "count", "live summary", "registradas", "registrados",
        "tengo", "do i have", "hay en", "are there"
    ];

    public static CopilotOrchestrationPlan BuildPlan(
        string? prompt,
        IReadOnlyList<ScreenFieldIssueDto>? activeScreenErrors,
        string? activeScreenKey)
    {
        string text = prompt?.Trim() ?? string.Empty;
        string norm = Normalize(text);
        bool hasScreen = !string.IsNullOrWhiteSpace(activeScreenKey);
        bool hasActiveErrors = activeScreenErrors != null && activeScreenErrors.Count > 0;
        bool isPastedValidation = CopilotPastedErrorParser.IsPastedValidationErrorPrompt(text);

        if (ContainsAny(norm, EscalationTriggers))
        {
            return new CopilotOrchestrationPlan(
                CopilotIntent.ExplicitEscalation,
                CopilotComplexityTiers.Fast,
                RequireDeterministic: true,
                RestrictRagToActiveScreen: false,
                EnableAbstentionGate: false,
                AllowedMcpTools: Array.Empty<string>(),
                IncludePermissionsInPrompt: false,
                Reasoning: "User requested human escalation.");
        }

        if (ContainsAny(norm, PermissionTriggers) && !hasActiveErrors)
        {
            return new CopilotOrchestrationPlan(
                CopilotIntent.Permissions,
                CopilotComplexityTiers.Fast,
                RequireDeterministic: true,
                RestrictRagToActiveScreen: false,
                EnableAbstentionGate: false,
                AllowedMcpTools: Array.Empty<string>(),
                IncludePermissionsInPrompt: true,
                Reasoning: "Authoritative RBAC permissions query.");
        }

        if (hasActiveErrors || isPastedValidation)
        {
            return new CopilotOrchestrationPlan(
                CopilotIntent.ValidationError,
                CopilotComplexityTiers.Fast,
                RequireDeterministic: isPastedValidation || hasActiveErrors,
                RestrictRagToActiveScreen: hasScreen,
                EnableAbstentionGate: true,
                AllowedMcpTools: hasScreen ? new[] { "vortex_get_screen_manifest" } : Array.Empty<string>(),
                IncludePermissionsInPrompt: false,
                Reasoning: "Form validation diagnostic query.");
        }

        if (ContainsAny(norm, LiveLookupTriggers))
        {
            return new CopilotOrchestrationPlan(
                CopilotIntent.LiveDataQuery,
                CopilotComplexityTiers.Standard,
                RequireDeterministic: false,
                RestrictRagToActiveScreen: false,
                EnableAbstentionGate: true,
                AllowedMcpTools: new[] { "vortex_query_operational_records", "vortex_get_screen_manifest" },
                IncludePermissionsInPrompt: false,
                Reasoning: "Operational live record lookup.");
        }

        if (ContainsAny(norm, PolicyTriggers))
        {
            return new CopilotOrchestrationPlan(
                CopilotIntent.CompanyPolicy,
                norm.Length > 140 ? CopilotComplexityTiers.Complex : CopilotComplexityTiers.Standard,
                RequireDeterministic: false,
                RestrictRagToActiveScreen: hasScreen,
                EnableAbstentionGate: true,
                AllowedMcpTools: new[] { "vortex_get_company_rules", "vortex_search_knowledge_rag" },
                IncludePermissionsInPrompt: false,
                Reasoning: "Company policy or business rule inquiry.");
        }

        if (hasScreen && ContainsAny(norm, ScreenHowToTriggers))
        {
            return new CopilotOrchestrationPlan(
                CopilotIntent.ScreenHowTo,
                norm.Length > 160 ? CopilotComplexityTiers.Complex : CopilotComplexityTiers.Fast,
                RequireDeterministic: false,
                RestrictRagToActiveScreen: true,
                EnableAbstentionGate: true,
                AllowedMcpTools: new[] { "vortex_get_screen_manifest", "vortex_get_visual_guides" },
                IncludePermissionsInPrompt: false,
                Reasoning: "Active screen usage or procedural question.");
        }

        bool isComplexCrossModule = norm.Length > 180 || norm.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length >= 24;
        return new CopilotOrchestrationPlan(
            CopilotIntent.CrossModuleHelp,
            isComplexCrossModule ? CopilotComplexityTiers.Complex : CopilotComplexityTiers.Standard,
            RequireDeterministic: false,
            RestrictRagToActiveScreen: false,
            EnableAbstentionGate: true,
            AllowedMcpTools: new[] { "vortex_search_knowledge_rag", "vortex_get_company_rules" },
            IncludePermissionsInPrompt: false,
            Reasoning: "General or cross-module ERP inquiry.");
    }

    public static object[] BuildOpenAiToolDefinitions(
        CopilotOrchestrationPlan plan,
        IVortexMcpServerService? mcpServer)
    {
        if (plan.AllowedMcpTools.Count == 0 || mcpServer == null)
            return Array.Empty<object>();

        var allowed = new HashSet<string>(plan.AllowedMcpTools, StringComparer.OrdinalIgnoreCase);
        return mcpServer.GetToolDescriptors()
            .Where(t => allowed.Contains(t.Name))
            .Select(t => (object)new
            {
                type = "function",
                function = new
                {
                    name = t.Name,
                    description = t.Description,
                    parameters = t.InputSchema
                }
            })
            .ToArray();
    }

    public static string AppendVerifiedUiActions(
        string replyText,
        CopilotPromptContext context,
        CopilotOrchestrationPlan plan,
        bool isEnglish)
    {
        if (string.IsNullOrWhiteSpace(replyText)
            || plan.Intent is CopilotIntent.Permissions or CopilotIntent.ExplicitEscalation)
        {
            return replyText;
        }

        var sb = new StringBuilder(replyText.TrimEnd());
        var allowedModules = context.AvailableModules ?? Array.Empty<CopilotNavigationSuggestionDto>();

        if (plan.Intent != CopilotIntent.ValidationError && context.RagHits != null)
        {
            foreach (var hit in context.RagHits.Take(3))
            {
                string? hint = isEnglish && !string.IsNullOrWhiteSpace(hit.UiActionHintEn)
                    ? hit.UiActionHintEn
                    : LocalizeUiHint(hit.UiActionHint, isEnglish);
                if (string.IsNullOrWhiteSpace(hint) || !hint.StartsWith("[[UI_", StringComparison.OrdinalIgnoreCase))
                    continue;
                if (!IsAllowedUiHint(hint, context.ScreenKey, allowedModules))
                    continue;
                if (!sb.ToString().Contains(hint, StringComparison.Ordinal))
                {
                    sb.AppendLine();
                    sb.Append(hint);
                }
            }
        }

        if (!string.IsNullOrWhiteSpace(context.ApprovedVisualGuideCode)
            && plan.Intent is CopilotIntent.ScreenHowTo or CopilotIntent.CrossModuleHelp or CopilotIntent.CompanyPolicy
            && !sb.ToString().Contains(context.ApprovedVisualGuideCode, StringComparison.Ordinal))
        {
            sb.AppendLine();
            sb.Append($"[[UI_GUIDE:{context.ApprovedVisualGuideCode}|{(isEnglish ? "Open Visual Guide" : "Ver Guía Visual Interactiva")}]]");
        }

        return sb.ToString().Trim();
    }

    public static bool IsAllowedUiHint(
        string hint,
        string? activeScreenKey,
        IReadOnlyList<CopilotNavigationSuggestionDto> availableModules)
    {
        if (hint.StartsWith("[[UI_NAV:", StringComparison.OrdinalIgnoreCase))
        {
            string? target = ExtractHintTarget(hint, "[[UI_NAV:");
            return !string.IsNullOrWhiteSpace(target)
                && availableModules.Any(m => string.Equals(m.RouteKey, target, StringComparison.OrdinalIgnoreCase));
        }

        if (hint.StartsWith("[[UI_FOCUS:", StringComparison.OrdinalIgnoreCase))
        {
            string? rawTarget = ExtractHintTarget(hint, "[[UI_FOCUS:");
            if (string.IsNullOrWhiteSpace(rawTarget)) return false;
            string screenPart = rawTarget.Split("::", StringSplitOptions.TrimEntries)[0];
            return (!string.IsNullOrWhiteSpace(activeScreenKey)
                    && string.Equals(screenPart, activeScreenKey, StringComparison.OrdinalIgnoreCase))
                || availableModules.Any(m => string.Equals(m.RouteKey, screenPart, StringComparison.OrdinalIgnoreCase));
        }

        return hint.StartsWith("[[UI_GUIDE:", StringComparison.OrdinalIgnoreCase);
    }

    public static string? ResolveOperationalLookupDomain(string? prompt, string? screenKey)
    {
        string norm = Normalize(prompt ?? string.Empty);
        if (ContainsAny(norm, ["bitacora", "trip log", "triplog"])) return "trip_logs";
        if (ContainsAny(norm, ["orden de compra", "ordenes de compra", "purchase order"])) return "purchase_orders";
        if (ContainsAny(norm, ["llanta", "llantas", "neumatico", "tire"])) return "tires";
        if (ContainsAny(norm, ["movimiento bancario", "movimientos bancarios", "bank movement"])) return "bank_movements";
        if (ContainsAny(norm, ["orden de trabajo", "ordenes de trabajo", "taller", "work order", "workshop"])) return "work_orders";
        if (ContainsAny(norm, ["unidad", "unidades", "tracto", "unit", "units", "placa"])) return "units";
        if (ContainsAny(norm, ["asignacion", "despacho", "viaje", "assignment", "dispatch"])) return "assignment_orders";
        if (ContainsAny(norm, ["factura", "cfdi", "invoice", "timbr"])) return "invoices";
        if (ContainsAny(norm, ["liquidacion", "liquidaciones", "settlement"])) return "trip_settlements";
        if (ContainsAny(norm, ["empleado", "operador", "chofer", "employee", "driver"])) return "employees";
        if (ContainsAny(norm, ["tanque", "diesel", "combustible", "tank", "fuel"])) return "fuel_tanks";
        if (ContainsAny(norm, ["cliente", "clientes", "customer"])) return "customers";

        string k = (screenKey ?? string.Empty).ToLowerInvariant();
        if (k.Contains("triplogistics")) return "trip_logs";
        if (k.Contains("purchaseorder")) return "purchase_orders";
        if (k.Contains("tire")) return "tires";
        if (k.Contains("bank")) return "bank_movements";
        if (k.Contains("workorder")) return "work_orders";
        if (k.Contains("assignmentorder")) return "assignment_orders";
        if (k.Contains("unit")) return "units";
        if (k.Contains("invoice")) return "invoices";
        if (k.Contains("tripsettlement")) return "trip_settlements";
        if (k.Contains("employee")) return "employees";
        if (k.Contains("tank") || k.Contains("fuel")) return "fuel_tanks";
        return k.Contains("customer") ? "customers" : null;
    }

    private static string? LocalizeUiHint(string? hint, bool isEnglish)
    {
        if (string.IsNullOrWhiteSpace(hint) || !isEnglish) return hint;
        return hint
            .Replace("|Ir a ", "|Go to ", StringComparison.Ordinal)
            .Replace("|Enfocar ", "|Focus ", StringComparison.Ordinal)
            .Replace("|Abrir Guía Visual · ", "|Open Visual Guide · ", StringComparison.Ordinal)
            .Replace("|Abrir Guía Visual", "|Open Visual Guide", StringComparison.Ordinal)
            .Replace("|Ver Guía Visual Interactiva", "|Open Visual Guide", StringComparison.Ordinal);
    }

    private static string? ExtractHintTarget(string hint, string prefix)
    {
        int pipeIdx = hint.IndexOf('|');
        int endIdx = pipeIdx > 0 ? pipeIdx : hint.IndexOf("]]", StringComparison.Ordinal);
        return endIdx <= prefix.Length ? null : hint[prefix.Length..endIdx].Trim();
    }

    private static bool ContainsAny(string norm, string[] needles) =>
        needles.Any(n => norm.Contains(Normalize(n), StringComparison.Ordinal));

    private static string Normalize(string text)
    {
        var decomposed = text.ToLowerInvariant().Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder(decomposed.Length);
        foreach (char ch in decomposed)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark)
                sb.Append(ch);
        }
        return sb.ToString().Normalize(NormalizationForm.FormC);
    }
}
