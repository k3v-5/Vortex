using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Governance.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Security;

public static partial class CorporateGovernanceEndpoints
{
    private static void MapD01169AssignmentOrderAndColdChainLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/assignment-order-containers", async (
            int? assignmentId,
            string? search,
            string? orderStatus,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var result = await service.QueryAssignmentOrderContainersLegacyAsync(
                resolvedCompanyId, assignmentId, search, orderStatus, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("QueryAssignmentOrderContainersD01169");

        group.MapPost("/assignment-order-containers", async (
            [FromBody] SaveAssignmentOrderContainerEditLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(request.CompanyId > 0 ? request.CompanyId : companyId, headerCompanyId, null, tenantContext);
            var result = await service.SaveAssignmentOrderContainerEditLegacyAsync(
                request with { CompanyId = resolvedCompanyId }, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("SaveAssignmentOrderContainerEditD01169");

        group.MapPost("/assignment-order-containers/{recordId:int}/rebuild-cartaporte", async (
            int recordId,
            string? user,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var result = await service.RebuildAssignmentCartaPortePdfLegacyAsync(
                resolvedCompanyId, recordId, user ?? tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("RebuildAssignmentCartaPortePdfD01169");

        group.MapGet("/cold-chain-monitoring", async (
            string? folio,
            bool? onlyExcursions,
            string? temperatureZone,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var result = await service.QueryColdChainTemperatureMonitorLegacyAsync(
                resolvedCompanyId, folio, onlyExcursions, temperatureZone, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("QueryColdChainTemperatureMonitorD01169");

        group.MapPost("/cold-chain-monitoring", async (
            [FromBody] RecordColdChainTemperatureLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(request.CompanyId > 0 ? request.CompanyId : companyId, headerCompanyId, null, tenantContext);
            var result = await service.RecordColdChainTemperatureReadingLegacyAsync(
                request with { CompanyId = resolvedCompanyId }, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("RecordColdChainTemperatureReadingD01169");
    }
}
