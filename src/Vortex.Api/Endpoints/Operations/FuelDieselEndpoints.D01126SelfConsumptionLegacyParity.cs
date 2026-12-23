using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.FuelDiesel.Services;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;

namespace Vortex.Api.Endpoints.Operations;

public static partial class FuelDieselEndpoints
{
    public static void MapD01126SelfConsumptionLegacyParity(RouteGroupBuilder group)
    {
        // 4. Yard Fuel Self Consumption (brwAutoconsumo.aspx)
        group.MapGet("/self-consumption/movements", async (
            [AsParameters] YardFuelSelfConsumptionFilterDto filter,
            IFuelDieselService service,
            ITenantContext tenant,
            CancellationToken ct) =>
        {
            var companyId = tenant.CurrentCompanyId != 0 ? tenant.CurrentCompanyId : 1;
            var result = await service.ListSelfConsumptionMovementsLegacyAsync(companyId, filter, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        })
        .WithName("FuelDiesel_ListSelfConsumptionMovementsLegacy")
        .RequireAuthorization();

        group.MapGet("/self-consumption/warehouses/{warehouseId:long}/metrics", async (
            long warehouseId,
            IFuelDieselService service,
            ITenantContext tenant,
            CancellationToken ct) =>
        {
            var companyId = tenant.CurrentCompanyId != 0 ? tenant.CurrentCompanyId : 1;
            var result = await service.GetYardFuelSummaryMetricsLegacyAsync(companyId, warehouseId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        })
        .WithName("FuelDiesel_GetYardFuelSummaryMetricsLegacy")
        .RequireAuthorization();

        group.MapPost("/self-consumption/adjustments", async (
            [FromBody] CreateYardFuelAdjustmentRequest request,
            IValidator<CreateYardFuelAdjustmentRequest> validator,
            IFuelDieselService service,
            ITenantContext tenant,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
            {
                return Results.BadRequest(Result<YardFuelSelfConsumptionMovementDto>.Failure(
                    string.Join("; ", validation.Errors.Select(e => e.ErrorMessage))));
            }

            var companyId = tenant.CurrentCompanyId != 0 ? tenant.CurrentCompanyId : 1;
            var result = await service.RegisterYardFuelAdjustmentLegacyAsync(companyId, request, tenant.CurrentUser, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/fuel-diesel/self-consumption/adjustments/{result.Value.Id}", result.Value)
                : Results.BadRequest(result);
        })
        .WithName("FuelDiesel_RegisterYardFuelAdjustmentLegacy")
        .RequireAuthorization();
    }
}
