using System;
using System.Threading;
using System.Threading.Tasks;

namespace Vortex.Application.Features.Authorization;

/// <summary>
/// Immutable audit log entry representing security-relevant events, denied requests, or mutating actions.
/// </summary>
public record SecurityAuditLogEntry
{
    public int? UserId { get; init; }
    public string? Username { get; init; }
    public int? CompanyId { get; init; }
    public string? ScreenKey { get; init; }
    public string Action { get; init; } = string.Empty;
    public string? HttpMethod { get; init; }
    public string? Route { get; init; }
    public int StatusCode { get; init; }
    public string? IpAddress { get; init; }
    public string? UserAgent { get; init; }
    public string? Details { get; init; }
    public DateTime TimestampUtc { get; init; } = DateTime.UtcNow;
}

/// <summary>
/// Service responsible for recording security audit entries to Master.SecurityAuditLogs.
/// </summary>
public interface ISecurityAuditLogger
{
    /// <summary>
    /// Asynchronously persists a security audit log record.
    /// </summary>
    Task LogAsync(SecurityAuditLogEntry entry, CancellationToken ct = default);
}
