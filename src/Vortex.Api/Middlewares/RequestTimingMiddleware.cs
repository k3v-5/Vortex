using System;
using System.Diagnostics;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Vortex.Application.Observability;
using Vortex.Infrastructure.Observability;

namespace Vortex.Api.Middlewares;

/// <summary>
/// Enterprise HTTP request timing and observability middleware.
/// Measures request duration, identifies route pattern templates (without dynamic IDs),
/// flags slow requests (>200ms default) and increments VortexMetrics counters.
/// </summary>
public class RequestTimingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestTimingMiddleware> _logger;
    private readonly ObservabilityOptions _options;

    public RequestTimingMiddleware(
        RequestDelegate next,
        ILogger<RequestTimingMiddleware> logger,
        IOptions<ObservabilityOptions> options)
    {
        _next = next;
        _logger = logger;
        _options = options.Value;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        long startTimestamp = Stopwatch.GetTimestamp();

        try
        {
            await _next(context);
        }
        finally
        {
            var elapsed = Stopwatch.GetElapsedTime(startTimestamp);
            double durationMs = elapsed.TotalMilliseconds;

            string method = context.Request.Method;
            string routePattern = ResolveRoutePattern(context);
            int statusCode = context.Response.StatusCode;

            string? userId = context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? context.User?.FindFirst("sub")?.Value;

            string? companyId = context.Request.Headers["X-Company-Id"].ToString();
            if (string.IsNullOrWhiteSpace(companyId)) companyId = null;

            string? screenKey = SanitizeScreenKey(context.Request.Headers["X-Screen-Key"].ToString());

            string traceId = Activity.Current?.TraceId.ToString() ?? context.TraceIdentifier;

            int threshold = _options.SlowRequestThresholdMs >= 0 ? _options.SlowRequestThresholdMs : 200;

            if (durationMs > threshold)
            {
                VortexMetrics.RecordSlowRequest();

                _logger.LogWarning(
                    "Slow HTTP request: {Method} {RoutePattern} responded {StatusCode} in {DurationMs:0.00} ms (ScreenKey: {ScreenKey}, CompanyId: {CompanyId}, UserId: {UserId}, TraceId: {TraceId})",
                    method, routePattern, statusCode, durationMs, screenKey ?? "N/A", companyId ?? "N/A", userId ?? "N/A", traceId);
            }
            else
            {
                _logger.LogInformation(
                    "HTTP {Method} {RoutePattern} responded {StatusCode} in {DurationMs:0.00} ms",
                    method, routePattern, statusCode, durationMs);
            }
        }
    }

    public static string ResolveRoutePattern(HttpContext context)
    {
        var endpoint = context.GetEndpoint();
        if (endpoint is RouteEndpoint routeEndpoint && !string.IsNullOrWhiteSpace(routeEndpoint.RoutePattern.RawText))
        {
            string raw = routeEndpoint.RoutePattern.RawText;
            return raw.StartsWith('/') ? raw : "/" + raw;
        }

        return context.Request.Path.Value ?? "/";
    }

    private static string? SanitizeScreenKey(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw) || raw.Length > 128)
        {
            return null;
        }

        // Allow alphanumeric, dot, hyphen, underscore
        foreach (char c in raw)
        {
            if (!((c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9') || c == '-' || c == '_' || c == '.'))
            {
                return null;
            }
        }

        return raw;
    }
}
