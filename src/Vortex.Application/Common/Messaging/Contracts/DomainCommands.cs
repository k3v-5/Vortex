using System;
using System.Collections.Generic;

namespace Vortex.Application.Common.Messaging.Contracts;

/// <summary>
/// Asynchronously records a security denial or critical audit entry off the HTTP request thread.
/// </summary>
public sealed record RecordSecurityAuditLogCommand(
    int? UserId,
    string? Username,
    int? CompanyId,
    string Action,
    int StatusCode,
    string HttpMethod,
    string Route,
    string? IpAddress,
    string? Details,
    DateTime TimestampUtc);

/// <summary>
/// Asynchronously dispatches a transactional email via SMTP/MailKit.
/// </summary>
public sealed record SendTransactionalEmailCommand(
    string ToEmail,
    string Subject,
    string BodyHtml,
    string? FromEmail = null);

/// <summary>
/// Asynchronously triggers heavy document/report generation.
/// </summary>
public sealed record GenerateReportCommand(
    int ReportId,
    int CompanyId,
    string ReportCode,
    string Format,
    Dictionary<string, string> Parameters,
    int RequestedByUserId);

/// <summary>
/// Asynchronously dispatches an operational or system notification.
/// </summary>
public sealed record DispatchNotificationCommand(
    int UserId,
    int CompanyId,
    string Title,
    string Message,
    string Severity,
    string? TargetUrl = null);

/// <summary>
/// Asynchronously processes an uploaded file (metadata extraction, thumbnailing, virus scanning).
/// </summary>
public sealed record ProcessUploadedFileCommand(
    string Bucket,
    string ObjectKey,
    string ContentType,
    long SizeBytes,
    string Sha256Hash);

/// <summary>
/// Asynchronously ingests a batch of frontend telemetry events.
/// </summary>
public sealed record IngestFrontendTelemetryCommand(
    string EventType,
    string ComponentName,
    string? ScreenKey,
    string? Details,
    DateTime TimestampUtc,
    int? UserId,
    int? CompanyId);

/// <summary>
/// Asynchronously records an unhandled exception or system incident.
/// </summary>
public sealed record RecordErrorIncidentCommand(
    string IncidentKey,
    string Title,
    string ErrorType,
    string StackTrace,
    string? Route,
    int? StatusCode,
    int? UserId,
    int? CompanyId);
