using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static partial class FuelAndDieselEndpoints
{
    private static void MapDieselPricingParityEndpoints(RouteGroupBuilder routeDieselGroup)
    {
        routeDieselGroup.MapPost("/legacy/prices", async (
            [FromBody] SaveFuelDieselPriceLegacyRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFuelAndDieselService service,
            CancellationToken ct) =>
        {
            int cid = request.CompanyId > 0 ? request.CompanyId : (companyIdHeader ?? tenantContext.CurrentCompanyId);
            var req = request with { CompanyId = cid, User = tenantContext.CurrentUser ?? request.User };
            var result = await service.SaveFuelDieselPriceLegacyAsync(req, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FuelAndDiesel_SaveLegacyDieselPrice");

        routeDieselGroup.MapGet("/legacy/prices/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFuelAndDieselService service,
            CancellationToken ct) =>
        {
            int cid = companyId ?? companyIdHeader ?? tenantContext.CurrentCompanyId;
            var result = await service.GetFuelDieselPriceByIdLegacyAsync(cid, id, ct);
            return result.IsSuccess && result.Value != null ? Results.Ok(result.Value) : Results.NotFound(new { error = "Precio de diesel no encontrado." });
        }).WithName("FuelAndDiesel_GetLegacyDieselPriceById");

        routeDieselGroup.MapGet("/legacy/prices", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFuelAndDieselService service,
            CancellationToken ct) =>
        {
            int cid = companyId ?? companyIdHeader ?? tenantContext.CurrentCompanyId;
            var result = await service.GetFuelDieselPricesLegacyAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FuelAndDiesel_GetLegacyDieselPrices");

        routeDieselGroup.MapDelete("/legacy/prices/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFuelAndDieselService service,
            CancellationToken ct) =>
        {
            int cid = companyId ?? companyIdHeader ?? tenantContext.CurrentCompanyId;
            var result = await service.DeleteFuelDieselPriceLegacyAsync(cid, id, tenantContext.CurrentUser ?? "SYSTEM", ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("FuelAndDiesel_DeleteLegacyDieselPrice");
    }
}
