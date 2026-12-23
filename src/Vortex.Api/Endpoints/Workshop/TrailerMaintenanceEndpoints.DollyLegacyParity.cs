using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Workshop;

public static class TrailerMaintenanceEndpointsDollyLegacyParity
{
    public static void MapDollyLegacyParity(RouteGroupBuilder trailerMaintenanceGroup)
    {
        trailerMaintenanceGroup.MapPost("/legacy-dollies/save", async (
            [FromBody] SaveTrailerDollyLegacyRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ITrailerMaintenanceService service,
            CancellationToken ct) =>
        {
            var cid = request.CompanyId > 0 ? request.CompanyId : (companyIdHeader ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1));
            var req = request with { CompanyId = cid };
            var result = await service.SaveTrailerDollyLegacyAsync(req, ct);
            return result.IsSuccess
                ? Results.Ok(new { message = "Guardado Correctamente", data = result.Value })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("TrailerMaintenance_SaveTrailerDollyLegacy");

        trailerMaintenanceGroup.MapDelete("/legacy-dollies/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            ITrailerMaintenanceService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.DeleteTrailerDollyLegacyAsync(cid, id, user ?? "SYSTEM", ct);
            return result.IsSuccess
                ? Results.Ok(new { message = result.Value })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("TrailerMaintenance_DeleteTrailerDollyLegacy");

        trailerMaintenanceGroup.MapGet("/legacy-dollies/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ITrailerMaintenanceService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetTrailerDollyByIdLegacyAsync(cid, id, ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.NotFound(new { error = result.Error });
        }).WithName("TrailerMaintenance_GetTrailerDollyByIdLegacy");

        trailerMaintenanceGroup.MapGet("/legacy-dollies", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ITrailerMaintenanceService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetTrailerDolliesLegacyAsync(cid, ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("TrailerMaintenance_GetTrailerDolliesLegacy");
    }
}
