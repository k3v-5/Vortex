using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.FleetPreventiveMaintenance;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Workshop;

public static partial class FleetPreventiveMaintenanceEndpoints
{
    public static void MapAvisoPrevioLegacyParity(RouteGroupBuilder mttoGroup)
    {
        mttoGroup.MapGet("/operations-incidents/legacy", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? filter,
            IFleetPreventiveMaintenanceService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = ResolveLegacyMttoCompanyId(companyId ?? companyIdHeader, tenantContext);
            var result = await service.GetOperationsIncidentsCatalogAsync(cid, filter, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetMtto_GetOperationsIncidentsLegacy");

        mttoGroup.MapGet("/operations-incidents/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            IFleetPreventiveMaintenanceService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = ResolveLegacyMttoCompanyId(companyId ?? companyIdHeader, tenantContext);
            var result = await service.GetOperationsIncidentCatalogByIdAsync(id, cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetMtto_GetOperationsIncidentLegacyById");

        mttoGroup.MapPost("/operations-incidents/legacy", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] SaveOperationsIncidentCatalogRequest request,
            IFleetPreventiveMaintenanceService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = request.CompanyId > 0 ? request.CompanyId : ResolveLegacyMttoCompanyId(companyId ?? companyIdHeader, tenantContext);
            var result = await service.SaveOperationsIncidentCatalogAsync(cid, request with { CompanyId = cid }, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetMtto_SaveOperationsIncidentLegacy");

        mttoGroup.MapDelete("/operations-incidents/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? user,
            IFleetPreventiveMaintenanceService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = ResolveLegacyMttoCompanyId(companyId ?? companyIdHeader, tenantContext);
            var result = await service.DeleteOperationsIncidentCatalogAsync(id, cid, user, ct);
            return result.IsSuccess ? Results.Ok(new { success = true, message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetMtto_DeleteOperationsIncidentLegacy");

        mttoGroup.MapGet("/fault-notices/legacy", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] int? vehicleId,
            [FromQuery] string? filter,
            IFleetPreventiveMaintenanceService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = ResolveLegacyMttoCompanyId(companyId ?? companyIdHeader, tenantContext);
            var result = await service.GetNoticesOfFaultLegacyAsync(cid, vehicleId, filter, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetMtto_GetNoticesOfFaultLegacy");

        mttoGroup.MapGet("/fault-notices/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            IFleetPreventiveMaintenanceService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = ResolveLegacyMttoCompanyId(companyId ?? companyIdHeader, tenantContext);
            var result = await service.GetNoticeOfFaultLegacyByIdAsync(id, cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetMtto_GetNoticeOfFaultLegacyById");

        mttoGroup.MapPost("/fault-notices/legacy", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] SaveNoticeOfFaultLegacyRequest request,
            IFleetPreventiveMaintenanceService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = request.CompanyId > 0 ? request.CompanyId : ResolveLegacyMttoCompanyId(companyId ?? companyIdHeader, tenantContext);
            var result = await service.SaveNoticeOfFaultLegacyAsync(cid, request with { CompanyId = cid }, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetMtto_SaveNoticeOfFaultLegacy");

        mttoGroup.MapDelete("/fault-notices/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? user,
            IFleetPreventiveMaintenanceService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = ResolveLegacyMttoCompanyId(companyId ?? companyIdHeader, tenantContext);
            var result = await service.DeleteNoticeOfFaultLegacyAsync(id, cid, user, ct);
            return result.IsSuccess ? Results.Ok(new { success = true, message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetMtto_DeleteNoticeOfFaultLegacy");

        mttoGroup.MapPost("/fault-notices/legacy/{id:int}/send-email", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? user,
            IFleetPreventiveMaintenanceService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = ResolveLegacyMttoCompanyId(companyId ?? companyIdHeader, tenantContext);
            var result = await service.SendNoticeOfFaultEmailLegacyAsync(id, cid, user, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetMtto_SendNoticeOfFaultEmailLegacy");
    }

    private static int ResolveLegacyMttoCompanyId(int? requested, ITenantContext tenantContext) =>
        requested.HasValue && requested.Value > 0 ? requested.Value : (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
}
