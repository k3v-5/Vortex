using System.Diagnostics;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Vortex.Application.Features.Authorization;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;

namespace Vortex.Api.Middlewares;

public partial class PermissionEnforcementMiddleware
{
    private static int? ResolveAuthenticatedUserId(HttpContext context, ICurrentUserContext userContext)
    {
        if (userContext.UserId.HasValue)
            return userContext.UserId.Value;

        var subClaim = context.User?.FindFirst(ClaimTypes.NameIdentifier) ?? context.User?.FindFirst("sub");
        return int.TryParse(subClaim?.Value, out int parsedId) ? parsedId : null;
    }

    private static async Task<(bool IsValid, int? TargetCompanyId)> TryResolveTargetCompanyAsync(
        HttpContext context,
        ISecurityAuditLogger auditLogger,
        ICurrentUserContext userContext,
        int userId,
        string httpMethod,
        string requestPath)
    {
        int? headerCompanyId = null;
        if (context.Request.Headers.TryGetValue("X-Company-Id", out var ch) && !string.IsNullOrWhiteSpace(ch))
        {
            if (!int.TryParse(ch, out int parsedHeader) || parsedHeader <= 0)
            {
                await RejectInvalidTenantAsync(context, auditLogger, userId, httpMethod, requestPath,
                    StatusCodes.Status400BadRequest, "INVALID_TENANT_ID", "Header X-Company-Id must be a positive integer.");
                return (false, null);
            }
            headerCompanyId = parsedHeader;
        }

        int? queryCompanyId = null;
        if (context.Request.Query.TryGetValue("companyId", out var cq) && !string.IsNullOrWhiteSpace(cq))
        {
            if (!int.TryParse(cq, out int parsedQuery) || parsedQuery <= 0)
            {
                await RejectInvalidTenantAsync(context, auditLogger, userId, httpMethod, requestPath,
                    StatusCodes.Status400BadRequest, "INVALID_TENANT_ID", "Query parameter companyId must be a positive integer.");
                return (false, null);
            }
            queryCompanyId = parsedQuery;
        }

        if (headerCompanyId.HasValue && queryCompanyId.HasValue && headerCompanyId.Value != queryCompanyId.Value)
        {
            await RejectInvalidTenantAsync(context, auditLogger, userId, httpMethod, requestPath,
                StatusCodes.Status403Forbidden, "TENANT_MISMATCH",
                $"Conflicting tenant identifiers: header {headerCompanyId.Value} vs query {queryCompanyId.Value}.");
            return (false, null);
        }

        int? jwtCompanyId = int.TryParse(context.User.FindFirst("company_id")?.Value, out int tcId) && tcId > 0 ? tcId : null;
        int? preScopedCompanyId = userContext.CompanyId is > 0 ? userContext.CompanyId : null;
        return (true, headerCompanyId ?? queryCompanyId ?? jwtCompanyId ?? preScopedCompanyId);
    }

    private static async Task RejectInvalidTenantAsync(
        HttpContext context,
        ISecurityAuditLogger auditLogger,
        int userId,
        string httpMethod,
        string requestPath,
        int statusCode,
        string code,
        string detail)
    {
        string title = statusCode == StatusCodes.Status400BadRequest ? "Bad Request" : "Forbidden";
        await WriteProblemDetailsAsync(context, statusCode, title, detail, code);

        await auditLogger.LogAsync(new SecurityAuditLogEntry
        {
            UserId = userId,
            Username = context.User.Identity?.Name,
            Action = code,
            StatusCode = statusCode,
            HttpMethod = httpMethod,
            Route = requestPath,
            IpAddress = context.Connection.RemoteIpAddress?.ToString(),
            Details = detail
        });
    }

    private static async Task WriteProblemDetailsAsync(
        HttpContext context,
        int statusCode,
        string title,
        string detail,
        string code)
    {
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/problem+json";

        string traceId = Activity.Current?.TraceId.ToString() ?? context.TraceIdentifier;

        var problem = new
        {
            type = statusCode == StatusCodes.Status401Unauthorized
                ? "https://tools.ietf.org/html/rfc7235#section-3.1"
                : "https://tools.ietf.org/html/rfc7231#section-6.5.3",
            title,
            status = statusCode,
            detail,
            instance = $"{context.Request.Method} {context.Request.Path}",
            traceId,
            code
        };

        await context.Response.WriteAsJsonAsync(problem);
    }
}
