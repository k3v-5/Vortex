using System;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Vortex.Api.Options;
using Vortex.Application.Features.Identity.DTOs;
using Vortex.Application.Features.Identity.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints;

public static class AuthEndpoints
{
    public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/health", (IHostEnvironment env) => Results.Ok(new
        {
            status = "Healthy",
            timestamp = DateTime.UtcNow,
            environment = env.EnvironmentName
        }))
        .WithName("HealthCheck")
        .AllowAnonymous();

        app.MapPost("/api/v1/auth/login", async (
            LoginRequestDto request,
            IAuthService authService,
            IOptions<AuthCookieOptions> authCookieOptionsAccessor,
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            string ipAddress = httpContext.Connection.RemoteIpAddress?.ToString() ?? "127.0.0.1";
            var result = await authService.LoginAsync(request, ipAddress, ct);
            if (result.IsFailure)
            {
                int statusCode = result.ErrorCode switch
                {
                    "AUTH_ACCOUNT_LOCKED" => StatusCodes.Status423Locked,
                    "AUTH_COMPANY_ACCESS_DENIED" => StatusCodes.Status403Forbidden,
                    "AUTH_ACCOUNT_INACTIVE" => StatusCodes.Status403Forbidden,
                    "VALIDATION_ERROR" => StatusCodes.Status400BadRequest,
                    _ => StatusCodes.Status401Unauthorized
                };
                return Results.Json(new { error = result.Error, code = result.ErrorCode }, statusCode: statusCode);
            }

            return Results.Ok(ApplyRefreshStrategy(result.Value!, authCookieOptionsAccessor.Value, httpContext));
        }).WithTags("Authentication & Identity").AllowAnonymous().WithName("AuthLogin");

        app.MapPost("/api/v1/auth/refresh", async (
            IAuthService authService,
            IOptions<AuthCookieOptions> authCookieOptionsAccessor,
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            var cookieOpts = authCookieOptionsAccessor.Value;
            var (refreshToken, companyId) = await ResolveRefreshRequestAsync(httpContext, cookieOpts, ct);
            string ipAddress = httpContext.Connection.RemoteIpAddress?.ToString() ?? "127.0.0.1";

            var result = await authService.RefreshTokenAsync(
                new RefreshTokenRequestDto { RefreshToken = refreshToken, CompanyId = companyId },
                ipAddress,
                ct);

            if (result.IsFailure)
            {
                int statusCode = result.ErrorCode switch
                {
                    "AUTH_TOKEN_REVOKED" => StatusCodes.Status403Forbidden,
                    "VALIDATION_ERROR" => StatusCodes.Status400BadRequest,
                    _ => StatusCodes.Status401Unauthorized
                };

                if (statusCode is StatusCodes.Status401Unauthorized or StatusCodes.Status403Forbidden)
                {
                    DeleteRefreshCookie(httpContext, cookieOpts);
                }

                return Results.Json(new { error = result.Error, code = result.ErrorCode }, statusCode: statusCode);
            }

            return Results.Ok(ApplyRefreshStrategy(result.Value!, cookieOpts, httpContext));
        }).WithTags("Authentication & Identity").AllowAnonymous().WithName("AuthRefreshToken");

        app.MapPost("/api/v1/auth/logout", async (
            IAuthService authService,
            IOptions<AuthCookieOptions> authCookieOptionsAccessor,
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            var cookieOpts = authCookieOptionsAccessor.Value;
            string ipAddress = httpContext.Connection.RemoteIpAddress?.ToString() ?? "127.0.0.1";
            var (refreshToken, _) = await ResolveRefreshRequestAsync(httpContext, cookieOpts, ct);

            await authService.LogoutAsync(refreshToken, ipAddress, ct);
            DeleteRefreshCookie(httpContext, cookieOpts);

            return Results.Ok(new { message = "Logged out successfully." });
        }).WithTags("Authentication & Identity").AllowAnonymous().WithName("AuthLogout");

        app.MapGet("/api/v1/auth/me", async (
            ICurrentUserContext userContext,
            IAuthService authService,
            CancellationToken ct) =>
        {
            if (!userContext.UserId.HasValue)
            {
                return Results.Unauthorized();
            }

            int companyId = userContext.CompanyId.GetValueOrDefault(1);
            var result = await authService.GetCurrentUserContextAsync(userContext.UserId.Value, companyId, ct);
            if (result.IsFailure)
            {
                return Results.NotFound(new { error = result.Error });
            }
            return Results.Ok(result.Value);
        }).WithTags("Authentication & Identity").RequireAuthorization().WithName("AuthGetCurrentUser");

        return app;
    }

    private static AuthTokenResponseDto ApplyRefreshStrategy(
        AuthTokenResponseDto dto,
        AuthCookieOptions cookieOpts,
        HttpContext httpContext)
    {
        string strategy = cookieOpts.GetNormalizedStrategy();
        if (cookieOpts.UsesCookie() && !string.IsNullOrWhiteSpace(dto.RefreshToken))
        {
            httpContext.Response.Cookies.Append(
                cookieOpts.GetEffectiveCookieName(),
                dto.RefreshToken,
                cookieOpts.BuildRefreshCookieOptions(httpContext));
        }

        return dto with
        {
            RefreshToken = cookieOpts.UsesBody() ? dto.RefreshToken : string.Empty,
            RefreshStrategy = strategy
        };
    }

    private static void DeleteRefreshCookie(HttpContext httpContext, AuthCookieOptions cookieOpts)
    {
        httpContext.Response.Cookies.Delete(
            cookieOpts.GetEffectiveCookieName(),
            cookieOpts.BuildDeleteCookieOptions(httpContext));
    }

    private static async Task<(string RefreshToken, int? CompanyId)> ResolveRefreshRequestAsync(
        HttpContext httpContext,
        AuthCookieOptions cookieOpts,
        CancellationToken ct)
    {
        RefreshTokenRequestDto? dto = null;
        if (httpContext.Request.ContentLength is > 0 ||
            (httpContext.Request.ContentLength is null &&
             httpContext.Request.ContentType?.Contains("json", StringComparison.OrdinalIgnoreCase) == true))
        {
            try
            {
                dto = await httpContext.Request.ReadFromJsonAsync<RefreshTokenRequestDto>(ct);
            }
            catch (JsonException)
            {
                // Empty or non-JSON body falls back cleanly to headers/query/cookie
            }
        }

        string cookieName = cookieOpts.GetEffectiveCookieName();
        string refreshToken = !string.IsNullOrWhiteSpace(dto?.RefreshToken)
            ? dto.RefreshToken.Trim()
            : (httpContext.Request.Cookies.TryGetValue(cookieName, out var cookieToken)
                ? cookieToken?.Trim() ?? string.Empty
                : string.Empty);

        int? companyId = dto?.CompanyId is > 0
            ? dto.CompanyId
            : ResolvePositiveIntHeaderOrQuery(httpContext);

        return (refreshToken, companyId);
    }

    private static int? ResolvePositiveIntHeaderOrQuery(HttpContext httpContext)
    {
        if (httpContext.Request.Headers.TryGetValue("X-Company-Id", out var headerVal) &&
            int.TryParse(headerVal, out int hdrCompanyId) &&
            hdrCompanyId > 0)
        {
            return hdrCompanyId;
        }

        if (httpContext.Request.Query.TryGetValue("companyId", out var queryVal) &&
            int.TryParse(queryVal, out int qryCompanyId) &&
            qryCompanyId > 0)
        {
            return qryCompanyId;
        }

        return null;
    }
}
