using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.Authorization;
using Vortex.Application.Features.ScreenControl;
using Vortex.Application.Features.ScreenControl.DTOs;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services.ScreenControl;

/// <summary>
/// Internal JSON-RPC 2.0 MCP server authenticated strictly via caller JWT claims,
/// enforcing RBAC, tenant isolation, sensitivity filtering, PII redaction, and quota auditing.
/// </summary>
public sealed class VortexMcpServerService : IVortexMcpServerService
{
    private static readonly IReadOnlyList<McpToolDescriptorDto> ToolDescriptors =
    [
        new McpToolDescriptorDto(
            "vortex_get_screen_manifest",
            "Returns the authorized ScreenManifest, filtered fields, allowed actions, and business rules for a screen.",
            new
            {
                type = "object",
                properties = new { screenKey = new { type = "string", description = "Canonical screen key, e.g. Fleet.AssignmentOrderBrowser" } },
                required = new[] { "screenKey" }
            }),
        new McpToolDescriptorDto(
            "vortex_get_company_rules",
            "Returns active company-specific and global business rules linked to a screen after RBAC verification.",
            new
            {
                type = "object",
                properties = new { screenKey = new { type = "string" } },
                required = new[] { "screenKey" }
            }),
        new McpToolDescriptorDto(
            "vortex_search_knowledge_rag",
            "Executes hybrid semantic + lexical search over Control.KnowledgeChunks pre-filtered by company, RBAC, and sensitivity.",
            new
            {
                type = "object",
                properties = new
                {
                    query = new { type = "string" },
                    screenKey = new { type = "string" },
                    topK = new { type = "integer", minimum = 1, maximum = 20 }
                },
                required = new[] { "query" }
            }),
        new McpToolDescriptorDto(
            "vortex_get_visual_guides",
            "Returns approved interactive visual guides and sensitivity-filtered hotspot steps for a screen.",
            new
            {
                type = "object",
                properties = new { screenKey = new { type = "string" } },
                required = new[] { "screenKey" }
            }),
        new McpToolDescriptorDto(
            "vortex_get_live_screen_diagnostics",
            "Returns recent sanitized Tier-1 field validation errors logged by the active user on a screen.",
            new
            {
                type = "object",
                properties = new { screenKey = new { type = "string" } },
                required = new[] { "screenKey" }
            }),
        new McpToolDescriptorDto(
            "vortex_query_operational_records",
            "Executes a read-only, tenant-isolated, RBAC- and sensitivity-filtered lookup of up to 10 live operational records.",
            new
            {
                type = "object",
                properties = new
                {
                    domain = new { type = "string", description = "One of: assignment_orders, units, work_orders, invoices, trip_settlements, employees, fuel_tanks, customers, trip_logs, purchase_orders, tires, bank_movements" },
                    searchTerm = new { type = "string" },
                    statusFilter = new { type = "string" },
                    maxRows = new { type = "integer", minimum = 1, maximum = 10 }
                },
                required = new[] { "domain" }
            })
    ];

    private readonly IScreenControlService _screenControlService;
    private readonly IVisualGuideService _visualGuideService;
    private readonly IRagKnowledgeService _ragService;
    private readonly IPermissionService _permissionService;
    private readonly ITenantCopilotQuotaService _quotaService;
    private readonly IPiiRedactionGuard _piiGuard;
    private readonly VortexDbContext _db;
    private readonly IOperationalRecordLookupService? _operationalLookup;

    public VortexMcpServerService(
        IScreenControlService screenControlService,
        IVisualGuideService visualGuideService,
        IRagKnowledgeService ragService,
        IPermissionService permissionService,
        ITenantCopilotQuotaService quotaService,
        IPiiRedactionGuard piiGuard,
        VortexDbContext db,
        IOperationalRecordLookupService? operationalLookup = null)
    {
        _screenControlService = screenControlService;
        _visualGuideService = visualGuideService;
        _ragService = ragService;
        _permissionService = permissionService;
        _quotaService = quotaService;
        _piiGuard = piiGuard;
        _db = db;
        _operationalLookup = operationalLookup;
    }

    public IReadOnlyList<McpToolDescriptorDto> GetToolDescriptors() => ToolDescriptors;

    public async Task<McpJsonRpcResponse> HandleJsonRpcAsync(
        int userId,
        int companyId,
        string username,
        bool isSuperAdmin,
        IReadOnlyCollection<string> roles,
        McpJsonRpcRequest request,
        CancellationToken ct = default)
    {
        string method = request.Method?.Trim() ?? string.Empty;

        if (method.Equals("initialize", StringComparison.OrdinalIgnoreCase))
        {
            return new McpJsonRpcResponse("2.0", request.Id, new
            {
                protocolVersion = "2024-11-05",
                serverInfo = new { name = "vortex-erp-mcp", version = "1.0.0" },
                capabilities = new { tools = new { listChanged = false } }
            });
        }

        if (method.Equals("tools/list", StringComparison.OrdinalIgnoreCase))
        {
            return new McpJsonRpcResponse("2.0", request.Id, new { tools = ToolDescriptors });
        }

        if (!method.Equals("tools/call", StringComparison.OrdinalIgnoreCase))
        {
            return new McpJsonRpcResponse("2.0", request.Id, null, new McpJsonRpcError(-32601, $"Método MCP no soportado: '{method}'."));
        }

        if (!TryExtractToolCall(request.Params, out string toolName, out JsonElement arguments))
        {
            return new McpJsonRpcResponse("2.0", request.Id, null, new McpJsonRpcError(-32602, "Se requiere params.name para tools/call."));
        }

        var sw = Stopwatch.StartNew();
        string? screenKey = TryGetStringArg(arguments, "screenKey");
        string sensitivityLevel = ScreenSensitivityResolver.ResolveMaxSensitivity(isSuperAdmin, roles, canExecute: false, canUpdate: isSuperAdmin);
        int redactionCount = 0;
        int estimatedTokens = 120;

        // Enforce company quota prior to tool execution
        var quotaCheck = await _quotaService.ConsumeUsageAsync(companyId, estimatedTokens, enforceLimit: true, ct);
        if (!quotaCheck.IsSuccess)
        {
            await RecordAuditAsync(companyId, userId, username, toolName, screenKey, sensitivityLevel, false, quotaCheck.ErrorCode, 0, 0, (int)sw.ElapsedMilliseconds, ct);
            return new McpJsonRpcResponse("2.0", request.Id, null, new McpJsonRpcError(-32004, quotaCheck.Error, new { code = quotaCheck.ErrorCode }));
        }

        object? payload = null;
        string? errorCode = null;
        string? errorMsg = null;

        switch (toolName)
        {
            case "vortex_get_screen_manifest":
            case "vortex_get_company_rules":
            {
                if (string.IsNullOrWhiteSpace(screenKey))
                {
                    errorCode = "INVALID_PARAMS";
                    errorMsg = "Argumento 'screenKey' requerido.";
                    break;
                }
                var res = await _screenControlService.GetEffectiveManifestForUserAsync(userId, companyId, screenKey, isSuperAdmin, roles, ct);
                if (!res.IsSuccess)
                {
                    errorCode = res.ErrorCode;
                    errorMsg = res.Error;
                    break;
                }
                sensitivityLevel = res.Value.CallerSensitivityLevel;
                payload = toolName == "vortex_get_company_rules"
                    ? (object)new { res.Value.ScreenKey, res.Value.TitleEs, res.Value.BusinessRules }
                    : res.Value;
                break;
            }
            case "vortex_search_knowledge_rag":
            {
                string? rawQuery = TryGetStringArg(arguments, "query");
                if (string.IsNullOrWhiteSpace(rawQuery))
                {
                    errorCode = "INVALID_PARAMS";
                    errorMsg = "Argumento 'query' requerido.";
                    break;
                }
                int topK = TryGetIntArg(arguments, "topK", 5);
                var res = await _ragService.SearchAsync(userId, companyId, new RagSearchRequest(rawQuery, screenKey, topK), isSuperAdmin, roles, ct);
                if (!res.IsSuccess)
                {
                    errorCode = res.ErrorCode;
                    errorMsg = res.Error;
                    break;
                }
                sensitivityLevel = res.Value.CallerSensitivityLevel;
                redactionCount = res.Value.RedactionCount;
                estimatedTokens = 150 + (res.Value.Hits.Count * 80);
                payload = res.Value;
                break;
            }
            case "vortex_get_visual_guides":
            {
                if (string.IsNullOrWhiteSpace(screenKey))
                {
                    errorCode = "INVALID_PARAMS";
                    errorMsg = "Argumento 'screenKey' requerido.";
                    break;
                }
                var res = await _visualGuideService.GetApprovedGuidesForScreenAsync(userId, companyId, screenKey, isSuperAdmin, roles, ct);
                if (!res.IsSuccess)
                {
                    errorCode = res.ErrorCode;
                    errorMsg = res.Error;
                    break;
                }
                payload = res.Value;
                break;
            }
            case "vortex_get_live_screen_diagnostics":
            {
                if (string.IsNullOrWhiteSpace(screenKey))
                {
                    errorCode = "INVALID_PARAMS";
                    errorMsg = "Argumento 'screenKey' requerido.";
                    break;
                }
                if (!isSuperAdmin)
                {
                    var perm = await _permissionService.HasPermissionAsync(userId, companyId, screenKey, "view", ct);
                    if (!perm.IsSuccess || !perm.Value)
                    {
                        errorCode = "AUTH-403";
                        errorMsg = $"Sin permiso VIEW sobre '{screenKey}'.";
                        break;
                    }
                }
                var rawIssues = await _db.ScreenValidationTelemetries
                    .AsNoTracking()
                    .Where(t => !t.IsDeleted && t.CompanyId == companyId && t.UserId == userId && t.ScreenKey == screenKey)
                    .OrderByDescending(t => t.OccurredAtUtc)
                    .Take(10)
                    .ToListAsync(ct);

                var sanitized = rawIssues.Select(i =>
                {
                    var r = _piiGuard.Redact(i.ErrorMessage);
                    redactionCount += r.RedactionCount;
                    return new { i.FieldName, i.FieldLabel, i.RuleType, i.ErrorCode, i.Severity, ErrorMessage = r.RedactedText, i.OccurredAtUtc };
                }).ToList();

                payload = new { ScreenKey = screenKey, IssueCount = sanitized.Count, Issues = sanitized };
                break;
            }
            case "vortex_query_operational_records":
            {
                string? domain = TryGetStringArg(arguments, "domain");
                if (string.IsNullOrWhiteSpace(domain))
                {
                    errorCode = "INVALID_PARAMS";
                    errorMsg = "Argumento 'domain' requerido.";
                    break;
                }
                if (_operationalLookup == null)
                {
                    errorCode = "SERVICE_UNAVAILABLE";
                    errorMsg = "El servicio de consulta operativa no está disponible.";
                    break;
                }
                var lookupReq = new OperationalRecordLookupRequest(
                    domain,
                    TryGetStringArg(arguments, "searchTerm"),
                    TryGetStringArg(arguments, "statusFilter"),
                    TryGetIntArg(arguments, "maxRows", 10));
                var res = await _operationalLookup.QueryRecordsAsync(userId, companyId, isSuperAdmin, roles, lookupReq, ct, recordAuditAndQuota: false);
                if (!res.IsSuccess)
                {
                    errorCode = res.ErrorCode;
                    errorMsg = res.Error;
                    break;
                }
                sensitivityLevel = res.Value.CallerSensitivityLevel;
                redactionCount = res.Value.RedactionCount;
                screenKey = res.Value.ScreenKey;
                estimatedTokens = 140 + (res.Value.TotalReturned * 20);
                payload = res.Value;
                break;
            }
            default:
                errorCode = "UNKNOWN_TOOL";
                errorMsg = $"Herramienta MCP desconocida: '{toolName}'.";
                break;
        }

        sw.Stop();
        bool succeeded = errorCode == null;
        await RecordAuditAsync(companyId, userId, username, toolName, screenKey, sensitivityLevel, succeeded, errorCode, estimatedTokens, redactionCount, (int)sw.ElapsedMilliseconds, ct);

        if (!succeeded)
        {
            int rpcCode = errorCode is "AUTH-403" or "SENSITIVITY_DENIED" or "FEATURE_DISABLED" ? -32003 : -32602;
            return new McpJsonRpcResponse("2.0", request.Id, null, new McpJsonRpcError(rpcCode, errorMsg ?? "Error ejecutando herramienta MCP.", new { code = errorCode }));
        }

        return new McpJsonRpcResponse("2.0", request.Id, new
        {
            content = new[]
            {
                new { type = "text", text = JsonSerializer.Serialize(payload) }
            },
            structuredContent = payload
        });
    }

    private async Task RecordAuditAsync(
        int companyId,
        int userId,
        string username,
        string toolName,
        string? screenKey,
        string sensitivityLevel,
        bool succeeded,
        string? errorCode,
        int estimatedTokens,
        int redactionCount,
        int latencyMs,
        CancellationToken ct)
    {
        var audit = new McpToolInvocationAudit
        {
            CompanyId = companyId,
            UserId = userId,
            Username = username,
            ToolName = toolName,
            ScreenKey = screenKey,
            CallerSensitivityLevel = sensitivityLevel,
            Succeeded = succeeded,
            ErrorCode = errorCode,
            EstimatedTokens = estimatedTokens,
            RedactionCount = redactionCount,
            LatencyMs = latencyMs,
            InvokedAtUtc = DateTime.UtcNow,
            CreatedBy = username
        };
        await _db.McpToolInvocationAudits.AddAsync(audit, ct);
        await _db.SaveChangesAsync(ct);
    }

    private static bool TryExtractToolCall(JsonElement? paramsElem, out string toolName, out JsonElement arguments)
    {
        toolName = string.Empty;
        arguments = default;
        if (!paramsElem.HasValue || paramsElem.Value.ValueKind != JsonValueKind.Object)
            return false;

        if (!paramsElem.Value.TryGetProperty("name", out var nameProp) || nameProp.ValueKind != JsonValueKind.String)
            return false;

        toolName = nameProp.GetString() ?? string.Empty;
        if (paramsElem.Value.TryGetProperty("arguments", out var argsProp) && argsProp.ValueKind == JsonValueKind.Object)
            arguments = argsProp;
        return !string.IsNullOrWhiteSpace(toolName);
    }

    private static string? TryGetStringArg(JsonElement args, string key) =>
        args.ValueKind == JsonValueKind.Object && args.TryGetProperty(key, out var p) && p.ValueKind == JsonValueKind.String
            ? p.GetString()
            : null;

    private static int TryGetIntArg(JsonElement args, string key, int fallback) =>
        args.ValueKind == JsonValueKind.Object && args.TryGetProperty(key, out var p) && p.TryGetInt32(out int val)
            ? val
            : fallback;
}
