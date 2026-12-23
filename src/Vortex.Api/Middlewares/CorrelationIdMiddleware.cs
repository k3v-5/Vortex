using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace Vortex.Api.Middlewares;

/// <summary>
/// Correlation and W3C TraceContext middleware.
/// Validates and propagates X-Correlation-Id and W3C traceparent headers,
/// binding them to Activity.Current and ILogger scope.
/// </summary>
public class CorrelationIdMiddleware
{
    public const string CorrelationIdHeader = "X-Correlation-Id";
    public const string TraceParentHeader = "traceparent";

    private readonly RequestDelegate _next;
    private readonly ILogger<CorrelationIdMiddleware> _logger;

    public CorrelationIdMiddleware(RequestDelegate next, ILogger<CorrelationIdMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // 1. Resolve master W3C TraceId
        var currentActivity = Activity.Current;
        string traceId = currentActivity?.TraceId.ToString() ?? context.TraceIdentifier;

        // 2. Validate incoming X-Correlation-Id
        string correlationId = traceId;
        if (context.Request.Headers.TryGetValue(CorrelationIdHeader, out var rawCorrelationId))
        {
            string? candidate = rawCorrelationId.ToString();
            if (IsValidCorrelationId(candidate))
            {
                correlationId = candidate!;
            }
        }

        // 3. Attach correlation.id tag to active span
        currentActivity?.SetTag("correlation.id", correlationId);

        // 4. Ensure response headers are set
        context.Response.Headers[CorrelationIdHeader] = correlationId;

        if (currentActivity != null && !string.IsNullOrWhiteSpace(currentActivity.Id))
        {
            context.Response.Headers[TraceParentHeader] = currentActivity.Id;
        }
        else if (!string.IsNullOrWhiteSpace(traceId))
        {
            context.Response.Headers[TraceParentHeader] = $"00-{traceId}-0000000000000001-01";
        }

        // 5. Push correlation and trace identifiers into structured logger scope
        using (_logger.BeginScope(new Dictionary<string, object>
        {
            ["CorrelationId"] = correlationId,
            ["TraceId"] = traceId
        }))
        {
            await _next(context);
        }
    }

    public static bool IsValidCorrelationId(string? value)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Length > 64)
        {
            return false;
        }

        foreach (char c in value)
        {
            if (!((c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9') || c == '-'))
            {
                return false;
            }
        }

        return true;
    }
}
