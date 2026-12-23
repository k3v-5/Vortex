using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Vortex.Application.Common.Caching;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Middlewares;

/// <summary>
/// Middleware enforcing RFC-compliant Idempotency-Key guarantees on mutating operations.
/// Prevents double charges, duplicate fiscal stamps, and duplicate payroll disbursements.
/// </summary>
public class IdempotencyMiddleware
{
    private const string IdempotencyHeader = "Idempotency-Key";
    private readonly RequestDelegate _next;
    private readonly ILogger<IdempotencyMiddleware> _logger;

    public IdempotencyMiddleware(RequestDelegate next, ILogger<IdempotencyMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context, ICacheService cache, ICurrentUserContext userContext)
    {
        var method = context.Request.Method;
        bool isMutating = HttpMethods.IsPost(method) || HttpMethods.IsPut(method) || HttpMethods.IsPatch(method);

        if (!isMutating || !context.Request.Headers.TryGetValue(IdempotencyHeader, out var rawKey) || string.IsNullOrWhiteSpace(rawKey))
        {
            await _next(context);
            return;
        }

        string idempotencyKey = rawKey.ToString().Trim();
        int companyId = userContext.CompanyId.GetValueOrDefault(1);
        string cacheKey = CacheKeyBuilder.BuildTenantKey(companyId, "idempotency", idempotencyKey);

        string? state = await cache.GetAsync<string>(cacheKey);

        if (string.Equals(state, "PROCESSING", StringComparison.OrdinalIgnoreCase))
        {
            _logger.LogWarning("Concurrent duplicate operation blocked by Idempotency-Key {Key}.", idempotencyKey);
            context.Response.StatusCode = StatusCodes.Status409Conflict;
            await context.Response.WriteAsJsonAsync(new
            {
                type = "https://tools.ietf.org/html/rfc7231#section-6.5.8",
                title = "Conflict",
                status = StatusCodes.Status409Conflict,
                detail = $"An operation with Idempotency-Key '{idempotencyKey}' is currently being processed. Please wait for it to complete."
            }, options: null, contentType: "application/problem+json");
            return;
        }

        if (string.Equals(state, "COMPLETED", StringComparison.OrdinalIgnoreCase))
        {
            _logger.LogWarning("Duplicate replay operation blocked by Idempotency-Key {Key}.", idempotencyKey);
            context.Response.StatusCode = StatusCodes.Status409Conflict;
            await context.Response.WriteAsJsonAsync(new
            {
                type = "https://tools.ietf.org/html/rfc7231#section-6.5.8",
                title = "Conflict",
                status = StatusCodes.Status409Conflict,
                detail = $"An operation with Idempotency-Key '{idempotencyKey}' has already been processed and finalized."
            }, options: null, contentType: "application/problem+json");
            return;
        }

        // Set key to PROCESSING with a 2-minute lock
        await cache.SetAsync(cacheKey, "PROCESSING", TimeSpan.FromMinutes(2));

        try
        {
            await _next(context);

            if (context.Response.StatusCode is >= 200 and < 300)
            {
                // Finalize key with 24-hour retention
                await cache.SetAsync(cacheKey, "COMPLETED", TimeSpan.FromHours(24));
            }
            else
            {
                // Non-2xx response: release key so user can retry
                await cache.RemoveAsync(cacheKey);
            }
        }
        catch
        {
            // Error occurred: unlock key to allow retries
            await cache.RemoveAsync(cacheKey);
            throw;
        }
    }
}
