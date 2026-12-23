using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.Authorization;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Authorization;

/// <summary>
/// Persists security audit events, denied requests, and mutating actions to Master.SecurityAuditLogs.
/// </summary>
public class SecurityAuditLogger : ISecurityAuditLogger
{
    private readonly VortexDbContext _dbContext;
    private readonly ILogger<SecurityAuditLogger> _logger;

    public SecurityAuditLogger(VortexDbContext dbContext, ILogger<SecurityAuditLogger> logger)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task LogAsync(SecurityAuditLogEntry entry, CancellationToken ct = default)
    {
        if (entry == null) return;

        try
        {
            var auditLog = new SecurityAuditLog(
                id: 0,
                userId: entry.UserId,
                username: entry.Username,
                companyId: entry.CompanyId,
                screenKey: entry.ScreenKey,
                action: entry.Action ?? "UNKNOWN",
                statusCode: entry.StatusCode,
                httpMethod: entry.HttpMethod,
                route: entry.Route,
                ipAddress: entry.IpAddress,
                userAgent: entry.UserAgent,
                details: entry.Details,
                timestampUtc: entry.TimestampUtc);

            _dbContext.SecurityAuditLogs.Add(auditLog);
            await _dbContext.SaveChangesAsync(ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to persist SecurityAuditLog for action '{Action}' by user '{Username}' (UserId: {UserId}).",
                entry.Action, entry.Username, entry.UserId);
        }
    }
}
