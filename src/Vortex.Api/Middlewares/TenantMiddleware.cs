using Vortex.Application.Tenancy;

namespace Vortex.Api.Middlewares;

public class TenantMiddleware
{
    private readonly RequestDelegate _next;

    public TenantMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, ITenantContext tenantContext)
    {
        int? headerCompanyId = null;
        if (context.Request.Headers.TryGetValue("X-Company-Id", out var headerVal) && !string.IsNullOrWhiteSpace(headerVal))
        {
            if (!int.TryParse(headerVal, out var parsed) || parsed <= 0)
            {
                context.Response.StatusCode = StatusCodes.Status400BadRequest;
                return;
            }
            headerCompanyId = parsed;
        }

        int? queryCompanyId = null;
        if (context.Request.Query.TryGetValue("companyId", out var queryVal) && !string.IsNullOrWhiteSpace(queryVal))
        {
            if (!int.TryParse(queryVal, out var parsedQuery) || parsedQuery <= 0)
            {
                context.Response.StatusCode = StatusCodes.Status400BadRequest;
                return;
            }
            queryCompanyId = parsedQuery;
        }

        if (headerCompanyId.HasValue && queryCompanyId.HasValue && headerCompanyId.Value != queryCompanyId.Value)
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            return;
        }

        int resolvedCompanyId = headerCompanyId ?? queryCompanyId ?? 1;
        var user = context.User?.Identity?.IsAuthenticated == true && !string.IsNullOrWhiteSpace(context.User.Identity.Name)
            ? context.User.Identity.Name
            : "SYSTEM_USER";

        tenantContext.SetTenant(resolvedCompanyId, user);
        context.Response.Headers.Append("X-Resolved-Tenant-Id", resolvedCompanyId.ToString());

        await _next(context);
    }
}
