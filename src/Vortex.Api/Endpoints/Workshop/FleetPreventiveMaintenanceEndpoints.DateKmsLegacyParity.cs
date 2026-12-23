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
    public static void MapPreventiveDateKmsLegacyParityEndpoints(this RouteGroupBuilder mttoGroup)
    {
        mttoGroup.MapGet("/preventive-monitoring/date-kms/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFleetPreventiveMaintenanceService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? tenantContext.CurrentCompanyId;
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.GetPreventiveMonitoringDateKmsLegacyAsync(cid, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetMtto_GetPreventiveMonitoringDateKmsLegacy");

        mttoGroup.MapPost("/preventive-monitoring/date-kms/legacy", async (
            [FromBody] SavePreventiveMonitoringDateKmLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFleetPreventiveMaintenanceService service,
            CancellationToken ct) =>
        {
            var cid = request.CompanyId > 0 ? request.CompanyId : (companyId ?? companyIdHeader ?? tenantContext.CurrentCompanyId);
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.SavePreventiveMonitoringDateKmsLegacyAsync(
                cid,
                request with { CompanyId = cid },
                tenantContext.CurrentUser ?? request.User ?? "SYSTEM",
                ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetMtto_SavePreventiveMonitoringDateKmsLegacy");
    }
}
