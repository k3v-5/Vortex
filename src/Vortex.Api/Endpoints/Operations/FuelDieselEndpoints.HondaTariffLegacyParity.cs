using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Features.FuelDiesel.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static partial class FuelDieselEndpoints
{
    private static void MapHondaTariffLegacyParityEndpoints(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/honda-fuel-tariffs", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFuelDieselService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.ListHondaFuelTariffCostingsLegacyAsync(cid, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res, false);
        }).WithName("FuelDiesel_ListLegacyHondaFuelTariffs");

        group.MapGet("/legacy/honda-fuel-tariffs/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFuelDieselService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetHondaFuelTariffCostingByIdLegacyAsync(cid, id, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("FuelDiesel_GetLegacyHondaFuelTariffById");

        group.MapPost("/legacy/honda-fuel-tariffs", async (
            [FromBody] SaveHondaFuelTariffCostingLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IValidator<SaveHondaFuelTariffCostingLegacyRequest> validator,
            IFuelDieselService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var normalized = request with { CompanyId = cid };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError != null) return validationError;
            var actor = EndpointTenantResolver.ResolveActor(request.User, tenantContext);
            var res = await service.SaveHondaFuelTariffCostingLegacyAsync(cid, normalized, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("FuelDiesel_SaveLegacyHondaFuelTariff");

        group.MapDelete("/legacy/honda-fuel-tariffs/{id:int}", async (
            int id,
            [FromQuery] string? user,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFuelDieselService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = EndpointTenantResolver.ResolveActor(user, tenantContext);
            var res = await service.DeleteHondaFuelTariffCostingLegacyAsync(cid, id, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).WithName("FuelDiesel_DeleteLegacyHondaFuelTariff");
    }
}
