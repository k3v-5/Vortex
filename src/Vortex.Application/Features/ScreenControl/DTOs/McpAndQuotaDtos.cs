using System;
using System.Collections.Generic;
using System.Text.Json;

namespace Vortex.Application.Features.ScreenControl.DTOs;

public record McpJsonRpcRequest(
    string Jsonrpc,
    object? Id,
    string Method,
    JsonElement? Params);

public record McpJsonRpcError(
    int Code,
    string Message,
    object? Data = null);

public record McpJsonRpcResponse(
    string Jsonrpc,
    object? Id,
    object? Result = null,
    McpJsonRpcError? Error = null);

public record McpToolDescriptorDto(
    string Name,
    string Description,
    object InputSchema);

public record McpToolInvocationAuditDto(
    int Id,
    int CompanyId,
    int UserId,
    string Username,
    string ToolName,
    string? ScreenKey,
    string CallerSensitivityLevel,
    bool Succeeded,
    string? ErrorCode,
    int EstimatedTokens,
    int RedactionCount,
    int LatencyMs,
    DateTime InvokedAtUtc);

public record TenantCopilotQuotaDto(
    int CompanyId,
    int MonthlyTokenLimit,
    int MonthlyTokensUsed,
    int DailyRequestLimit,
    int DailyRequestsUsed,
    string PeriodYearMonth,
    int AlertThresholdPercent,
    bool BlockOnQuotaExceeded,
    bool IsNearLimit,
    bool IsExceeded);

public record UpsertTenantCopilotQuotaRequest(
    int MonthlyTokenLimit,
    int DailyRequestLimit,
    int AlertThresholdPercent,
    bool BlockOnQuotaExceeded);
