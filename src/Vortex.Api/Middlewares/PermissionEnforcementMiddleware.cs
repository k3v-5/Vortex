using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Vortex.Application.Common.Caching;
using Vortex.Application.Features.Authorization;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;

namespace Vortex.Api.Middlewares;

/// <summary>
/// Global authorization middleware providing route-map enforcement, HTTP verb permission inference,
/// explicit action overrides, deny-by-default on unmapped routes, and security audit logging.
/// </summary>
public partial class PermissionEnforcementMiddleware
{
    private static readonly TimeSpan RouteCacheDuration = TimeSpan.FromMinutes(10);
    private static readonly string RouteCacheKey = CacheKeyBuilder.BuildGlobalKey("route_maps", "active");

    private static readonly HashSet<string> AnonymousExactPaths = new(StringComparer.OrdinalIgnoreCase)
    {
        "/health",
        "/api/v1/auth/login",
        "/api/v1/auth/refresh"
    };

    private static readonly string[] AnonymousPathPrefixes = new[]
    {
        "/health",
        "/openapi",
        "/legacy"
    };

    private readonly RequestDelegate _next;
    private readonly ILogger<PermissionEnforcementMiddleware> _logger;

    public PermissionEnforcementMiddleware(
        RequestDelegate next,
        ILogger<PermissionEnforcementMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(
        HttpContext context,
        IPermissionService permissionService,
        ISecurityAuditLogger auditLogger,
        ICurrentUserContext userContext,
        VortexDbContext dbContext,
        ICacheService cache,
        IWebHostEnvironment env)
    {
        var requestPath = context.Request.Path.Value ?? string.Empty;
        var httpMethod = context.Request.Method;

        // 1. AllowAnonymous & Logout Audit Check
        if (requestPath.Equals("/api/v1/auth/logout", StringComparison.OrdinalIgnoreCase))
        {
            await _next(context);

            if (context.User?.Identity?.IsAuthenticated == true)
            {
                int? authUserId = ResolveAuthenticatedUserId(context, userContext);
                int? authCompanyId = userContext.CompanyId ??
                    (int.TryParse(context.User.FindFirst("company_id")?.Value, out int jwtCompId) && jwtCompId > 0 ? jwtCompId : null);

                await auditLogger.LogAsync(new SecurityAuditLogEntry
                {
                    UserId = authUserId,
                    Username = userContext.Username ?? context.User.Identity?.Name,
                    CompanyId = authCompanyId,
                    Action = "LOGOUT",
                    StatusCode = context.Response.StatusCode,
                    HttpMethod = httpMethod,
                    Route = requestPath,
                    IpAddress = context.Connection.RemoteIpAddress?.ToString(),
                    Details = "User session logged out."
                });
            }

            return;
        }

        var endpoint = context.GetEndpoint();
        if (endpoint?.Metadata.GetMetadata<IAllowAnonymous>() != null ||
            AnonymousExactPaths.Contains(requestPath) ||
            AnonymousPathPrefixes.Any(prefix => requestPath.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)))
        {
            await _next(context);
            return;
        }

        // 3. Authentication Check
        if (context.User?.Identity?.IsAuthenticated != true)
        {
            await WriteProblemDetailsAsync(
                context,
                StatusCodes.Status401Unauthorized,
                "Unauthorized",
                "Authentication is required to access this resource.",
                "AUTH-401");

            await auditLogger.LogAsync(new SecurityAuditLogEntry
            {
                Action = "UNAUTHORIZED_ACCESS",
                StatusCode = StatusCodes.Status401Unauthorized,
                HttpMethod = httpMethod,
                Route = requestPath,
                IpAddress = context.Connection.RemoteIpAddress?.ToString(),
                Details = "Request rejected due to missing or invalid authentication token."
            });

            return;
        }

        // Resolve authenticated user ID
        int? userId = userContext.UserId;
        if (!userId.HasValue)
        {
            var subClaim = context.User.FindFirst(ClaimTypes.NameIdentifier) ?? context.User.FindFirst("sub");
            if (int.TryParse(subClaim?.Value, out int parsedId))
            {
                userId = parsedId;
            }
        }

        if (!userId.HasValue)
        {
            await WriteProblemDetailsAsync(
                context,
                StatusCodes.Status401Unauthorized,
                "Unauthorized",
                "Authenticated identity is missing user identifier claim.",
                "AUTH-401");

            return;
        }
        // Resolve & strictly validate tenant header/query BEFORE any endpoint executes
        var (isTenantValid, targetCompanyId) = await TryResolveTargetCompanyAsync(
            context, auditLogger, userContext, userId.Value, httpMethod, requestPath);
        if (!isTenantValid)
        {
            return;
        }

        if (!userContext.UserId.HasValue)
        {
            string username = context.User.Identity?.Name ?? context.User.FindFirst(ClaimTypes.Name)?.Value ?? "authenticated_user";
            bool isSuperAdmin = context.User.FindFirst("is_super_admin")?.Value?.Equals("true", StringComparison.OrdinalIgnoreCase) == true;
            userContext.SetUser(userId.Value, username, targetCompanyId, isSuperAdmin, context.User.FindAll(ClaimTypes.Role).Select(c => c.Value));
        }

        // 4. Authenticated Core Session Endpoints
        if (requestPath.Equals("/api/v1/auth/me", StringComparison.OrdinalIgnoreCase))
        {
            await _next(context);
            return;
        }

        // 5. Company Access Check
        if (!targetCompanyId.HasValue || targetCompanyId.Value <= 0)
        {
            await RejectInvalidTenantAsync(context, auditLogger, userId.Value, httpMethod, requestPath,
                StatusCodes.Status403Forbidden, "AUTH-403", "Missing or invalid tenant company context.");
            return;
        }

        int companyId = targetCompanyId.Value;

        if (!userContext.IsSuperAdmin)
        {
            bool hasCompanyAccess = await userContext.HasCompanyAccessAsync(companyId);
            if (!hasCompanyAccess)
            {
                await WriteProblemDetailsAsync(
                    context,
                    StatusCodes.Status403Forbidden,
                    "Forbidden",
                    "User does not have access to the specified company.",
                    "AUTH-403");

                await auditLogger.LogAsync(new SecurityAuditLogEntry
                {
                    UserId = userId.Value,
                    Username = userContext.Username ?? context.User.Identity?.Name,
                    CompanyId = companyId,
                    Action = "COMPANY_ACCESS_DENIED",
                    StatusCode = StatusCodes.Status403Forbidden,
                    HttpMethod = httpMethod,
                    Route = requestPath,
                    IpAddress = context.Connection.RemoteIpAddress?.ToString(),
                    Details = $"Access denied to CompanyId {companyId}."
                });

                return;
            }
        }

        // 5b. Authenticated & Company-Verified Personal Navigation, Screen Control Self-Service & Support Copilot
        // Admin screen-control endpoints (/api/v1/screen-control/*) remain RBAC-enforced at node 912.
        if (requestPath.Equals("/api/v1/navigation/user-menu", StringComparison.OrdinalIgnoreCase) ||
            requestPath.Equals("/api/v1/navigation/user-context", StringComparison.OrdinalIgnoreCase) ||
            requestPath.Equals("/api/v1/navigation/screen-control/flags", StringComparison.OrdinalIgnoreCase) ||
            requestPath.Equals("/api/v1/navigation/screen-control/rag/search", StringComparison.OrdinalIgnoreCase) ||
            requestPath.Equals("/api/v1/navigation/screen-control/mcp/tools", StringComparison.OrdinalIgnoreCase) ||
            requestPath.Equals("/api/v1/navigation/screen-control/mcp", StringComparison.OrdinalIgnoreCase) ||
            requestPath.StartsWith("/api/v1/navigation/screen-control/effective/", StringComparison.OrdinalIgnoreCase) ||
            requestPath.StartsWith("/api/v1/navigation/screen-control/guides/", StringComparison.OrdinalIgnoreCase) ||
            requestPath.StartsWith("/api/v1/navigation/support-copilot/", StringComparison.OrdinalIgnoreCase))
        {
            await _next(context);
            return;
        }

        // 6. Route Matching against Master.ApiRoutePermissionMaps
        var routeMaps = await cache.GetOrCreateAsync(
            RouteCacheKey,
            async ct => await dbContext.ApiRoutePermissionMaps
                .IgnoreQueryFilters()
                .AsNoTracking()
                .Where(m => m.IsActive && !m.IsDeleted)
                .ToListAsync(ct),
            CacheEntryOptions.L2Only(RouteCacheDuration),
            context.RequestAborted) ?? new List<ApiRoutePermissionMap>();

        var candidateMaps = routeMaps
            .Where(m => requestPath.StartsWith(m.RoutePrefix, StringComparison.OrdinalIgnoreCase))
            .ToList();

        if (candidateMaps.Count == 0)
        {
            // Deny by default on unmapped routes
            await WriteProblemDetailsAsync(
                context,
                StatusCodes.Status403Forbidden,
                "Forbidden",
                "Access denied: route is unmapped or access is forbidden.",
                "AUTH-403");

            await auditLogger.LogAsync(new SecurityAuditLogEntry
            {
                UserId = userId.Value,
                Username = userContext.Username ?? context.User.Identity?.Name,
                CompanyId = companyId,
                Action = "DENIED_UNMAPPED_ROUTE",
                StatusCode = StatusCodes.Status403Forbidden,
                HttpMethod = httpMethod,
                Route = requestPath,
                IpAddress = context.Connection.RemoteIpAddress?.ToString(),
                Details = $"No active route permission mapping found for {requestPath}."
            });

            return;
        }

        // Match by method-specific map or fallback to wildcard method map with longest prefix match
        var matchedMap = candidateMaps.FirstOrDefault(m => string.Equals(m.HttpMethod, httpMethod, StringComparison.OrdinalIgnoreCase))
            ?? candidateMaps.Where(m => string.IsNullOrEmpty(m.HttpMethod)).OrderByDescending(m => m.RoutePrefix.Length).FirstOrDefault();

        if (matchedMap == null)
        {
            await WriteProblemDetailsAsync(
                context,
                StatusCodes.Status403Forbidden,
                "Forbidden",
                "Access denied: HTTP method is not permitted on this route.",
                "AUTH-403");

            await auditLogger.LogAsync(new SecurityAuditLogEntry
            {
                UserId = userId.Value,
                Username = userContext.Username ?? context.User.Identity?.Name,
                CompanyId = companyId,
                Action = "DENIED_UNPERMITTED_METHOD",
                StatusCode = StatusCodes.Status403Forbidden,
                HttpMethod = httpMethod,
                Route = requestPath,
                IpAddress = context.Connection.RemoteIpAddress?.ToString(),
                Details = $"Method {httpMethod} not permitted for route {requestPath}."
            });

            return;
        }

        // 7. Infer Permission (Decision D6)
        string requiredPermission;
        if (!string.IsNullOrWhiteSpace(matchedMap.RequiredPermission))
        {
            requiredPermission = matchedMap.RequiredPermission;
        }
        else if (requestPath.Contains("/export", StringComparison.OrdinalIgnoreCase))
        {
            requiredPermission = Permissions.Export;
        }
        else if (requestPath.Contains("/approve", StringComparison.OrdinalIgnoreCase) ||
                 requestPath.Contains("/stamp", StringComparison.OrdinalIgnoreCase) ||
                 requestPath.Contains("/process", StringComparison.OrdinalIgnoreCase))
        {
            requiredPermission = Permissions.Execute;
        }
        else if (HttpMethods.IsPost(httpMethod) &&
                 requestPath.StartsWith("/api/v1/browsers/", StringComparison.OrdinalIgnoreCase) &&
                 requestPath.EndsWith("/query", StringComparison.OrdinalIgnoreCase))
        {
            requiredPermission = Permissions.View;
        }
        else
        {
            requiredPermission = httpMethod.ToUpperInvariant() switch
            {
                "GET" or "HEAD" => Permissions.View,
                "POST" => Permissions.Create,
                "PUT" or "PATCH" => Permissions.Update,
                "DELETE" => Permissions.Delete,
                _ => Permissions.View
            };
        }

        // 8. Permission Evaluation
        var permissionResult = await permissionService.HasNodePermissionAsync(
            userId.Value,
            companyId,
            matchedMap.MenuNodeId,
            requiredPermission,
            context.RequestAborted);

        if (permissionResult.IsFailure || !permissionResult.Value)
        {
            await WriteProblemDetailsAsync(
                context,
                StatusCodes.Status403Forbidden,
                "Forbidden",
                $"Access denied: User lacks '{requiredPermission}' permission for this resource.",
                "AUTH-403");

            await auditLogger.LogAsync(new SecurityAuditLogEntry
            {
                UserId = userId.Value,
                Username = userContext.Username ?? context.User.Identity?.Name,
                CompanyId = companyId,
                ScreenKey = matchedMap.MenuNodeId.ToString(),
                Action = $"DENIED_{requiredPermission.ToUpperInvariant()}",
                StatusCode = StatusCodes.Status403Forbidden,
                HttpMethod = httpMethod,
                Route = requestPath,
                IpAddress = context.Connection.RemoteIpAddress?.ToString(),
                Details = $"Permission '{requiredPermission}' denied for node {matchedMap.MenuNodeId}."
            });

            return;
        }

        // 9. Allowed execution
        await _next(context);

        // 10. Audit mutating actions (POST, PUT, PATCH, DELETE)
        bool isMutating = httpMethod is "POST" or "PUT" or "PATCH" or "DELETE";
        if (isMutating)
        {
            await auditLogger.LogAsync(new SecurityAuditLogEntry
            {
                UserId = userId.Value,
                Username = userContext.Username ?? context.User.Identity?.Name,
                CompanyId = companyId,
                ScreenKey = matchedMap.MenuNodeId.ToString(),
                Action = $"{httpMethod.ToUpperInvariant()}_{requiredPermission.ToUpperInvariant()}",
                StatusCode = context.Response.StatusCode,
                HttpMethod = httpMethod,
                Route = requestPath,
                IpAddress = context.Connection.RemoteIpAddress?.ToString(),
                Details = $"Action '{requiredPermission}' executed on node {matchedMap.MenuNodeId} resulting in status {context.Response.StatusCode}."
            });
        }
    }
}
