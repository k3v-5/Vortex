using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

/// <summary>
/// Per-company monthly token and daily request quotas for AI Copilot and MCP orchestration.
/// </summary>
public class TenantCopilotQuota : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int MonthlyTokenLimit { get; set; } = 500_000;
    public int MonthlyTokensUsed { get; set; } = 0;
    public int DailyRequestLimit { get; set; } = 1_000;
    public int DailyRequestsUsed { get; set; } = 0;
    public string PeriodYearMonth { get; set; } = DateTime.UtcNow.ToString("yyyy-MM");
    public string LastRequestDayUtc { get; set; } = DateTime.UtcNow.ToString("yyyy-MM-dd");
    public int AlertThresholdPercent { get; set; } = 80;
    public bool BlockOnQuotaExceeded { get; set; } = true;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

/// <summary>
/// Security and performance audit record for every internal MCP JSON-RPC tool invocation (never stores raw PII).
/// </summary>
public class McpToolInvocationAudit : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string ToolName { get; set; } = string.Empty;
    public string? ScreenKey { get; set; }
    public string CallerSensitivityLevel { get; set; } = ScreenSensitivityLevels.Internal;
    public bool Succeeded { get; set; } = true;
    public string? ErrorCode { get; set; }
    public int EstimatedTokens { get; set; } = 0;
    public int RedactionCount { get; set; } = 0;
    public int LatencyMs { get; set; } = 0;
    public DateTime InvokedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
