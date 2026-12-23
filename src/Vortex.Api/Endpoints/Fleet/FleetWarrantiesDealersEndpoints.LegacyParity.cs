using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.FleetWarrantiesAndDealers.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Fleet;

public static class FleetWarrantiesDealersEndpointsLegacyParity
{
    public static void MapDealersLegacyParity(RouteGroupBuilder fleetWarrantiesGroup)
    {
        fleetWarrantiesGroup.MapPost("/dealers/legacy-save", async (
            [FromBody] SaveAuthorizedDealerLegacyRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFleetWarrantiesAndDealersService service,
            CancellationToken ct) =>
        {
            var cid = request.CompanyId > 0 ? request.CompanyId : (companyIdHeader ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1));
            var req = request with { CompanyId = cid };
            var result = await service.SaveDealerLegacyAsync(req, ct);
            return result.IsSuccess
                ? Results.Ok(new { message = $"¡Distribuidor <b>{result.Value.Id}</b> registrado correctamente!", dealer = result.Value })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetWarranties_SaveDealerLegacy");

        fleetWarrantiesGroup.MapDelete("/dealers/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            IFleetWarrantiesAndDealersService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.DeleteDealerLegacyAsync(cid, id, user ?? "SYSTEM", ct);
            return result.IsSuccess
                ? Results.Ok(new { message = result.Value })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetWarranties_DeleteDealerLegacy");

        fleetWarrantiesGroup.MapGet("/dealers/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFleetWarrantiesAndDealersService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetDealerByIdLegacyAsync(cid, id, ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetWarranties_GetDealerByIdLegacy");
    }
}
