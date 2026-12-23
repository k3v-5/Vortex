using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Common.Messaging;
using Vortex.Application.Common.Messaging.Contracts;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints;

public sealed record FrontendEventDto(
    string EventType,
    string ComponentName,
    string? ScreenKey,
    string? Details,
    DateTime? TimestampUtc);

public sealed record FrontendTelemetryBatchRequest(List<FrontendEventDto> Events);

public sealed record ReportIncidentRequest(
    string? IncidentKey,
    string Title,
    string ErrorType,
    string StackTrace,
    string? Route,
    int? StatusCode,
    Dictionary<string, string>? Metadata);

/// <summary>
/// Rate-limited, FluentValidated, PII-redacted endpoints for SPA telemetry and error incident reporting.
/// </summary>
public static partial class TelemetryEndpoints
{
    private const int MaxBatchSize = 100;

    private static readonly FrontendTelemetryBatchRequestValidator BatchValidator = new();
    private static readonly ReportIncidentRequestValidator IncidentValidator = new();

    [GeneratedRegex(@"[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}", RegexOptions.Compiled)]
    private static partial Regex EmailRegex();

    [GeneratedRegex(@"Bearer\s+[A-Za-z0-9\-_]+\.[A-Za-z0-9\-_]+\.[A-Za-z0-9\-_]+", RegexOptions.IgnoreCase | RegexOptions.Compiled)]
    private static partial Regex JwtRegex();

    [GeneratedRegex(@"(password|token|secret|authorization|apikey|api_key)\s*[:=]\s*[^\s,;""']+", RegexOptions.IgnoreCase | RegexOptions.Compiled)]
    private static partial Regex SecretPairRegex();

    public static IEndpointRouteBuilder MapTelemetryEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/telemetry")
            .AllowAnonymous()
            .RequireRateLimiting("telemetry")
            .WithTags("Telemetry");

        group.MapPost("/frontend-events", async (
            FrontendTelemetryBatchRequest? request,
            IMessageBus bus,
            ICurrentUserContext userContext,
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            if (request == null)
                return Results.BadRequest(new { error = "Request payload is required." });

            var validation = await BatchValidator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage).ToArray() });

            var eventsToProcess = request.Events.Count > MaxBatchSize
                ? request.Events.GetRange(0, MaxBatchSize)
                : request.Events;

            (int? userId, int? companyId) = ResolveOptionalActor(userContext, httpContext);

            foreach (var evt in eventsToProcess)
            {
                var cmd = new IngestFrontendTelemetryCommand(
                    evt.EventType.Trim(),
                    evt.ComponentName.Trim(),
                    evt.ScreenKey?.Trim(),
                    RedactPii(evt.Details, 1000),
                    evt.TimestampUtc ?? DateTime.UtcNow,
                    userId,
                    companyId);

                await bus.PublishAsync(cmd, ct);
            }

            return Results.Accepted(value: new { success = true, count = eventsToProcess.Count });
        });

        group.MapPost("/report-incident", async (
            ReportIncidentRequest? request,
            IMessageBus bus,
            ICurrentUserContext userContext,
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            if (request == null)
                return Results.BadRequest(new { error = "Request payload is required." });

            var validation = await IncidentValidator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage).ToArray() });

            string incidentKey = string.IsNullOrWhiteSpace(request.IncidentKey)
                ? $"vtx-inc-{Guid.NewGuid():N}"
                : request.IncidentKey.Trim();

            (int? userId, int? companyId) = ResolveOptionalActor(userContext, httpContext);

            var cmd = new RecordErrorIncidentCommand(
                incidentKey,
                RedactPii(request.Title, 250) ?? "Frontend Incident",
                request.ErrorType.Trim(),
                RedactPii(request.StackTrace, 2000) ?? string.Empty,
                RedactPii(request.Route ?? httpContext.Request.Path.Value, 300),
                request.StatusCode,
                userId,
                companyId);

            await bus.PublishAsync(cmd, ct);

            return Results.Accepted(value: new { success = true, incidentKey });
        });

        return app;
    }

    private static (int? UserId, int? CompanyId) ResolveOptionalActor(ICurrentUserContext userContext, HttpContext httpContext)
    {
        int? userId = userContext.UserId;
        int? companyId = userContext.CompanyId;

        if (!userId.HasValue && httpContext.User?.Identity?.IsAuthenticated == true)
        {
            var sub = httpContext.User.FindFirst(ClaimTypes.NameIdentifier) ?? httpContext.User.FindFirst("sub");
            if (int.TryParse(sub?.Value, out int id))
            {
                userId = id;
            }
        }

        return (userId, companyId);
    }

    private static string? RedactPii(string? input, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(input)) return input;

        string redacted = EmailRegex().Replace(input.Trim(), "[REDACTED_EMAIL]");
        redacted = JwtRegex().Replace(redacted, "Bearer [REDACTED_TOKEN]");
        redacted = SecretPairRegex().Replace(redacted, "$1=[REDACTED]");

        return redacted.Length <= maxLength ? redacted : redacted[..maxLength];
    }

    private sealed class FrontendTelemetryBatchRequestValidator : AbstractValidator<FrontendTelemetryBatchRequest>
    {
        public FrontendTelemetryBatchRequestValidator()
        {
            RuleFor(x => x.Events)
                .NotNull().WithMessage("Events list is required.")
                .NotEmpty().WithMessage("Events list cannot be empty.")
                .Must(e => e.Count <= MaxBatchSize).WithMessage($"Events batch cannot exceed {MaxBatchSize} items.");

            RuleForEach(x => x.Events).ChildRules(evt =>
            {
                evt.RuleFor(e => e.EventType)
                    .NotEmpty().WithMessage("EventType is required.")
                    .MaximumLength(80);
                evt.RuleFor(e => e.ComponentName)
                    .NotEmpty().WithMessage("ComponentName is required.")
                    .MaximumLength(120);
                evt.RuleFor(e => e.ScreenKey).MaximumLength(120);
                evt.RuleFor(e => e.Details).MaximumLength(2000);
            });
        }
    }

    private sealed class ReportIncidentRequestValidator : AbstractValidator<ReportIncidentRequest>
    {
        public ReportIncidentRequestValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Incident title is required.")
                .MaximumLength(250);
            RuleFor(x => x.ErrorType)
                .NotEmpty().WithMessage("ErrorType is required.")
                .MaximumLength(100);
            RuleFor(x => x.IncidentKey).MaximumLength(100);
            RuleFor(x => x.StackTrace).MaximumLength(4000);
            RuleFor(x => x.Route).MaximumLength(300);
            RuleFor(x => x.StatusCode)
                .InclusiveBetween(100, 599)
                .When(x => x.StatusCode.HasValue);
        }
    }
}
