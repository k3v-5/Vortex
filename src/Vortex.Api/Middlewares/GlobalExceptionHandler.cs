using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Vortex.Api.Middlewares;

/// <summary>
/// RFC 9457 compliant global exception handler for unhandled exceptions.
/// Emits structured problem+json with traceId, instance, and sanitized details.
/// </summary>
public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;
    private readonly IHostEnvironment _env;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger, IHostEnvironment env)
    {
        _logger = logger;
        _env = env;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        string traceId = Activity.Current?.TraceId.ToString() ?? httpContext.TraceIdentifier;

        _logger.LogError(
            exception,
            "Unhandled exception processing {Method} {Path}: {Message} (TraceId: {TraceId})",
            httpContext.Request.Method,
            httpContext.Request.Path,
            exception.Message,
            traceId);

        httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
        httpContext.Response.ContentType = "application/problem+json";

        string detail = _env.IsDevelopment()
            ? exception.ToString()
            : "An unexpected error occurred while processing your request. Please contact system administrator.";

        var problemDetails = new ProblemDetails
        {
            Status = StatusCodes.Status500InternalServerError,
            Title = "Internal Server Error",
            Type = "https://tools.ietf.org/html/rfc7231#section-6.6.1",
            Detail = detail,
            Instance = $"{httpContext.Request.Method} {httpContext.Request.Path}"
        };

        problemDetails.Extensions["traceId"] = traceId;
        problemDetails.Extensions["code"] = "INTERNAL_SERVER_ERROR";

        await httpContext.Response.WriteAsJsonAsync(problemDetails, options: null, contentType: "application/problem+json", cancellationToken);
        return true;
    }
}
