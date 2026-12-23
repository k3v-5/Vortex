using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.ScreenControl;
using Vortex.Application.Features.ScreenControl.DTOs;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.ScreenControl;

internal static class McpAndQuotaEndpoints
{
    internal static void MapMcpAndQuotaEndpoints(RouteGroupBuilder userGroup, RouteGroupBuilder adminGroup)
    {
        // Internal JWT MCP Server endpoints (self-service for authenticated & company-verified users)
        userGroup.MapGet("/mcp/tools", (IVortexMcpServerService mcpService) =>
            Results.Ok(mcpService.GetToolDescriptors()))
            .WithName("ListInternalMcpTools");

        userGroup.MapPost("/mcp", async (
            McpJsonRpcRequest rpcRequest,
            ICurrentUserContext userContext,
            IVortexMcpServerService mcpService,
            CancellationToken ct) =>
        {
            if (!userContext.UserId.HasValue || !userContext.CompanyId.HasValue)
                return Results.Unauthorized();

            var response = await mcpService.HandleJsonRpcAsync(
                userContext.UserId.Value,
                userContext.CompanyId.Value,
                userContext.Username ?? "authenticated_user",
                userContext.IsSuperAdmin,
                userContext.Roles,
                rpcRequest,
                ct);

            return Results.Ok(response);
        }).WithName("InvokeInternalMcpServer");

        // Admin Token Quotas & MCP Audit endpoints (RBAC node 912)
        adminGroup.MapGet("/quotas", async (
            int? companyId,
            ICurrentUserContext userContext,
            ITenantCopilotQuotaService quotaService,
            CancellationToken ct) =>
        {
            int targetCompanyId = ResolveTargetCompanyId(userContext, companyId);
            var res = await quotaService.GetQuotaAsync(targetCompanyId, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(res);
        }).WithName("AdminGetTenantCopilotQuota");

        adminGroup.MapPut("/quotas", async (
            UpsertTenantCopilotQuotaRequest request,
            int? companyId,
            ICurrentUserContext userContext,
            ITenantCopilotQuotaService quotaService,
            CancellationToken ct) =>
        {
            int targetCompanyId = ResolveTargetCompanyId(userContext, companyId);
            string actor = userContext.Username ?? "SYSTEM";
            var res = await quotaService.UpsertQuotaAsync(targetCompanyId, request, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(res);
        }).WithName("AdminUpsertTenantCopilotQuota");

        adminGroup.MapGet("/mcp/audit", async (
            int? companyId,
            int? take,
            ICurrentUserContext userContext,
            ITenantCopilotQuotaService quotaService,
            CancellationToken ct) =>
        {
            int targetCompanyId = ResolveTargetCompanyId(userContext, companyId);
            var res = await quotaService.ListRecentAuditsAsync(targetCompanyId, take ?? 50, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(res);
        }).WithName("AdminListMcpInvocationAudits");
    }

    private static int ResolveTargetCompanyId(ICurrentUserContext userContext, int? requestedCompanyId)
    {
        if (userContext.IsSuperAdmin && requestedCompanyId.HasValue && requestedCompanyId.Value > 0)
            return requestedCompanyId.Value;
        return userContext.CompanyId.GetValueOrDefault(1);
    }
}
