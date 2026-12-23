using System;
using System.Diagnostics;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Vortex.Api.Middlewares;

/// <summary>
/// Global exception handling middleware emitting RFC 9457 ProblemDetails with traceId.
/// </summary>
public class GlobalExceptionMiddleware
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
    };

    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;
    private readonly IHostEnvironment _env;

    public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger, IHostEnvironment env)
    {
        _next = next;
        _logger = logger;
        _env = env;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            string traceId = Activity.Current?.TraceId.ToString() ?? context.TraceIdentifier;

            _logger.LogError(
                ex,
                "Unhandled exception processing {Method} {Path}: {Message} (TraceId: {TraceId})",
                context.Request.Method,
                context.Request.Path,
                ex.Message,
                traceId);

            await HandleExceptionAsync(context, ex, traceId);
        }
    }

    private Task HandleExceptionAsync(HttpContext context, Exception exception, string traceId)
    {
        context.Response.ContentType = "application/problem+json";
        context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

        string detail = _env.IsDevelopment()
            ? exception.ToString()
            : "An unexpected error occurred while processing your request. Please contact system administrator.";

        var problemDetails = new ProblemDetails
        {
            Status = (int)HttpStatusCode.InternalServerError,
            Title = "Internal Server Error",
            Type = "https://tools.ietf.org/html/rfc7231#section-6.6.1",
            Detail = detail,
            Instance = $"{context.Request.Method} {context.Request.Path}"
        };

        problemDetails.Extensions["traceId"] = traceId;
        problemDetails.Extensions["code"] = "INTERNAL_SERVER_ERROR";

        var json = JsonSerializer.Serialize(problemDetails, JsonOptions);
        return context.Response.WriteAsync(json);
    }
}
