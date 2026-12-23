using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Vortex.Application.Common.Communications;
using Vortex.Application.Common.Messaging;
using Vortex.Application.Common.Messaging.Contracts;
using Vortex.Application.Observability;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Messaging.Handlers;

/// <summary>
/// Asynchronously persists security audit log entries to PostgreSQL without blocking HTTP threads.
/// </summary>
public class SecurityAuditLogHandler : IMessageHandler<RecordSecurityAuditLogCommand>
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<SecurityAuditLogHandler> _logger;

    public SecurityAuditLogHandler(IServiceProvider serviceProvider, ILogger<SecurityAuditLogHandler> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    public async Task HandleAsync(RecordSecurityAuditLogCommand message, CancellationToken ct = default)
    {
        var sw = Stopwatch.StartNew();
        try
        {
            using var scope = _serviceProvider.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<VortexDbContext>();

            var entry = new SecurityAuditLog
            {
                UserId = message.UserId,
                Username = message.Username,
                CompanyId = message.CompanyId,
                Action = message.Action,
                StatusCode = message.StatusCode,
                HttpMethod = message.HttpMethod,
                Route = message.Route,
                IpAddress = message.IpAddress,
                Details = message.Details,
                TimestampUtc = message.TimestampUtc,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = message.Username ?? "SYSTEM"
            };

            db.SecurityAuditLogs.Add(entry);
            await db.SaveChangesAsync(ct);

            sw.Stop();
            VortexMetrics.RecordMessageHandled("security_audit", "success");
            VortexMetrics.RecordMessageDuration(sw.Elapsed.TotalMilliseconds);
        }
        catch (Exception ex)
        {
            sw.Stop();
            VortexMetrics.RecordMessageHandled("security_audit", "error");
            VortexMetrics.RecordMessageDuration(sw.Elapsed.TotalMilliseconds);
            _logger.LogError(ex, "Failed to persist security audit log asynchronously for route {Route}.", message.Route);
            throw;
        }
    }
}

/// <summary>
/// Asynchronously dispatches transactional email via IEmailSender and fails explicitly on provider error or missing configuration.
/// </summary>
public class SendTransactionalEmailHandler : IMessageHandler<SendTransactionalEmailCommand>
{
    private readonly ILogger<SendTransactionalEmailHandler> _logger;
    private readonly IEmailSender? _emailSender;

    public SendTransactionalEmailHandler(
        ILogger<SendTransactionalEmailHandler> logger,
        IEmailSender? emailSender = null)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _emailSender = emailSender;
    }

    public async Task HandleAsync(SendTransactionalEmailCommand message, CancellationToken ct = default)
    {
        var sw = Stopwatch.StartNew();
        try
        {
            if (_emailSender == null)
            {
                throw new InvalidOperationException("No IEmailSender provider is registered to dispatch transactional email.");
            }

            var sendResult = await _emailSender.SendAsync(
                new EmailMessage(message.ToEmail, message.Subject, message.BodyHtml, message.FromEmail),
                ct);

            if (sendResult.IsFailure)
            {
                throw new InvalidOperationException(
                    sendResult.Error ?? $"Error al enviar correo ({sendResult.ErrorCode ?? "EMAIL_FAILURE"}).");
            }

            sw.Stop();
            VortexMetrics.RecordMessageHandled("send_email", "success");
            VortexMetrics.RecordMessageDuration(sw.Elapsed.TotalMilliseconds);
        }
        catch (Exception ex)
        {
            sw.Stop();
            VortexMetrics.RecordMessageHandled("send_email", "error");
            VortexMetrics.RecordMessageDuration(sw.Elapsed.TotalMilliseconds);
            _logger.LogError(ex, "Failed to dispatch email to {ToEmail}.", message.ToEmail);
            throw;
        }
    }
}

/// <summary>
/// Asynchronously ingests frontend telemetry events, recording metrics and optional database audit.
/// </summary>
public class IngestFrontendTelemetryHandler : IMessageHandler<IngestFrontendTelemetryCommand>
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<IngestFrontendTelemetryHandler> _logger;

    public IngestFrontendTelemetryHandler(
        ILogger<IngestFrontendTelemetryHandler> logger,
        IServiceProvider? serviceProvider = null)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _serviceProvider = serviceProvider!;
    }

    public async Task HandleAsync(IngestFrontendTelemetryCommand message, CancellationToken ct = default)
    {
        var sw = Stopwatch.StartNew();
        try
        {
            VortexMetrics.RecordFrontendEvent(message.EventType);

            if (_serviceProvider != null)
            {
                using var scope = _serviceProvider.CreateScope();
                var db = scope.ServiceProvider.GetService<VortexDbContext>();
                if (db != null)
                {
                    db.ScreenValidationTelemetries.Add(new ScreenValidationTelemetry
                    {
                        CompanyId = message.CompanyId ?? 0,
                        UserId = message.UserId ?? 0,
                        ScreenKey = Truncate(message.ScreenKey ?? message.ComponentName, 120),
                        FieldName = Truncate(message.ComponentName, 120),
                        FieldLabel = Truncate(message.EventType, 120),
                        RuleType = "TELEMETRY",
                        ErrorCode = Truncate(message.EventType.ToUpperInvariant(), 40),
                        Severity = "INFO",
                        ErrorMessage = Truncate(message.Details ?? string.Empty, 1000),
                        OccurredAtUtc = message.TimestampUtc,
                        CreatedAtUtc = DateTime.UtcNow,
                        CreatedBy = message.UserId?.ToString() ?? "SPA_TELEMETRY"
                    });
                    await db.SaveChangesAsync(ct);
                }
            }

            sw.Stop();
            VortexMetrics.RecordMessageHandled("frontend_telemetry", "success");
            VortexMetrics.RecordMessageDuration(sw.Elapsed.TotalMilliseconds);
        }
        catch (Exception ex)
        {
            sw.Stop();
            VortexMetrics.RecordMessageHandled("frontend_telemetry", "error");
            VortexMetrics.RecordMessageDuration(sw.Elapsed.TotalMilliseconds);
            _logger.LogError(ex, "Failed to ingest frontend telemetry {EventType}.", message.EventType);
            throw;
        }
    }

    private static string Truncate(string value, int maxLength)
        => string.IsNullOrEmpty(value) ? string.Empty : (value.Length <= maxLength ? value : value[..maxLength]);
}
