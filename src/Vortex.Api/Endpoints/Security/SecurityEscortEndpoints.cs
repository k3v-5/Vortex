using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.Security.DTOs;
using Vortex.Application.Features.Security.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Security;

public static class SecurityEscortEndpoints
{
    public static IEndpointRouteBuilder MapSecurityEscortEndpoints(this IEndpointRouteBuilder app)
    {
        var securityGroup = app.MapGroup("/api/v1/security").WithTags("Security");

        securityGroup.MapGet("/claims", async (
            int? companyId,
            string? status,
            ITenantContext tenantContext, ISecurityEscortService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetAccidentClaimsAsync(cid, status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetAccidentClaims");

        securityGroup.MapGet("/claims/{id:int}", async (
            int id,
            int? companyId,
            ITenantContext tenantContext, ISecurityEscortService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetAccidentClaimByIdAsync(cid, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result);
        }).WithName("GetAccidentClaimById");

        securityGroup.MapPost("/claims", async (
            CreateAccidentClaimRequest request,
            int? companyId,
            ITenantContext tenantContext, ISecurityEscortService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.CreateAccidentClaimAsync(cid, request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/security/claims/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("CreateAccidentClaim");

        securityGroup.MapPost("/claims/{id:int}/status", async (
            int id,
            UpdateAccidentClaimStatusRequest request,
            int? companyId,
            ITenantContext tenantContext, ISecurityEscortService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.UpdateAccidentClaimStatusAsync(cid, id, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("UpdateAccidentClaimStatus");

        securityGroup.MapGet("/escorts", async (
            int? companyId,
            string? status,
            ITenantContext tenantContext, ISecurityEscortService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetSecurityEscortsAsync(cid, status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetSecurityEscorts");

        securityGroup.MapPost("/escorts", async (
            CreateSecurityEscortRequest request,
            int? companyId,
            ITenantContext tenantContext, ISecurityEscortService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.CreateSecurityEscortAsync(cid, request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/security/escorts/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("CreateSecurityEscort");

        securityGroup.MapPost("/escorts/{id:int}/status", async (
            int id,
            UpdateSecurityEscortStatusRequest request,
            int? companyId,
            ITenantContext tenantContext, ISecurityEscortService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.UpdateSecurityEscortStatusAsync(cid, id, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("UpdateSecurityEscortStatus");

        securityGroup.MapGet("/engine-cuts", async (
            int? companyId,
            ITenantContext tenantContext, ISecurityEscortService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetEngineCutProtocolsAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetEngineCutProtocols");

        securityGroup.MapPost("/engine-cuts/request", async (
            RequestEngineCutRequest request,
            int? companyId,
            ITenantContext tenantContext, ISecurityEscortService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.RequestEngineCutAsync(cid, request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/security/engine-cuts/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("RequestEngineCut");

        securityGroup.MapPost("/engine-cuts/{id:int}/restore", async (
            int id,
            RestoreEngineCutRequest request,
            int? companyId,
            ITenantContext tenantContext, ISecurityEscortService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.RestoreEngineCutAsync(cid, id, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("RestoreEngineCut");

        securityGroup.MapGet("/dashboard-summary", async (
            int? companyId,
            ITenantContext tenantContext, ISecurityEscortService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetSecurityDashboardSummaryAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetSecurityDashboardSummary");

        SecurityEscortEndpointsD0188LegacyParity.MapEngineCutProtocolLegacyParity(securityGroup);
        SecurityEscortEndpointsD0198SiniestroLegacyParity.MapSiniestroDetalleLegacyParity(securityGroup);

        return app;
    }

    private static int ResolveCompanyId(int? companyId, ITenantContext ctx) =>
        companyId.HasValue && companyId.Value > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
