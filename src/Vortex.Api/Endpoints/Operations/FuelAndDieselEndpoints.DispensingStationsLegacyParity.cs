using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static class FuelAndDieselEndpointsDispensingStationsLegacyParity
{
    public static RouteGroupBuilder MapFuelDispensingStationsLegacyEndpoints(this RouteGroupBuilder group)
    {
        group.MapPost("/dispensing-stations/legacy", async (
            [FromBody] SaveDieselDispensingStationLegacyRequest request,
            IFuelAndDieselService service,
            CancellationToken ct) =>
        {
            var result = await service.SaveDieselDispensingStationLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Fuel_SaveDieselDispensingStationLegacy");

        group.MapDelete("/dispensing-stations/{id:int}/legacy", async (
            int id,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            IFuelAndDieselService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.DeleteDieselDispensingStationLegacyAsync(cid, id, user ?? "SYSTEM", ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("Fuel_DeleteDieselDispensingStationLegacy");

        group.MapGet("/dispensing-stations/{id:int}/legacy", async (
            int id,
            [FromQuery] int? companyId,
            ITenantContext tenantContext,
            IFuelAndDieselService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetDieselDispensingStationByIdLegacyAsync(cid, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Fuel_GetDieselDispensingStationByIdLegacy");

        group.MapGet("/dispensing-stations/legacy", async (
            [FromQuery] int? companyId,
            ITenantContext tenantContext,
            IFuelAndDieselService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetDieselDispensingStationsLegacyAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Fuel_GetDieselDispensingStationsLegacy");

        return group;
    }
}
