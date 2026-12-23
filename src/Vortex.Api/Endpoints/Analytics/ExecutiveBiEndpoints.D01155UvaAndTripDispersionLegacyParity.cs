using System.Linq;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;

namespace Vortex.Api.Endpoints.Analytics;

public static partial class ExecutiveBiEndpoints
{
    private static void MapD01155UvaAndTripDispersionLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/uva-dictamens", async (
            [FromQuery] int companyId,
            [FromQuery] string? economicNumber,
            [FromQuery] string? verificationCenter,
            [FromQuery] string? hologramNumber,
            [FromQuery] string? overallResult,
            IExecutiveBiService service,
            CancellationToken ct) =>
        {
            var result = await service.QueryUvaVerificationDictamensLegacyAsync(
                companyId, economicNumber, verificationCenter, hologramNumber, overallResult, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("ExecutiveBi_QueryUvaDictamensLegacy");

        group.MapPost("/uva-dictamens", async (
            [FromBody] UpsertUvaVerificationDictamenLegacyRequest request,
            IValidator<UpsertUvaVerificationDictamenLegacyRequest> validator,
            IExecutiveBiService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.UpsertUvaVerificationDictamenLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("ExecutiveBi_UpsertUvaDictamenLegacy");

        group.MapPost("/trip-dispersion-orders/query", async (
            [FromBody] TripDispersionOrderFilterLegacyRequest filter,
            IExecutiveBiService service,
            CancellationToken ct) =>
        {
            var result = await service.QueryTripDispersionOrdersLegacyAsync(filter, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("ExecutiveBi_QueryTripDispersionOrdersLegacy");

        group.MapPost("/trip-dispersion-orders", async (
            [FromBody] UpsertTripDispersionOrderLegacyRequest request,
            IValidator<UpsertTripDispersionOrderLegacyRequest> validator,
            IExecutiveBiService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.UpsertTripDispersionOrderLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("ExecutiveBi_UpsertTripDispersionOrderLegacy");

        group.MapPost("/trip-dispersion-orders/assign-carrier", async (
            [FromBody] AssignCarrierToDispersionOrdersLegacyRequest request,
            IValidator<AssignCarrierToDispersionOrdersLegacyRequest> validator,
            IExecutiveBiService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.AssignCarrierToDispersionOrdersLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("ExecutiveBi_AssignCarrierToDispersionOrdersLegacy");

        group.MapPost("/trip-dispersion-orders/{orderId:int}/unassign-carrier", async (
            int orderId,
            [FromQuery] int companyId,
            [FromQuery] string user,
            IExecutiveBiService service,
            CancellationToken ct) =>
        {
            var result = await service.UnassignCarrierFromDispersionOrderLegacyAsync(companyId, orderId, user, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("ExecutiveBi_UnassignCarrierFromDispersionOrderLegacy");

        group.MapPost("/trip-dispersion-orders/{orderId:int}/unassign-power-unit", async (
            int orderId,
            [FromQuery] int companyId,
            [FromQuery] string user,
            IExecutiveBiService service,
            CancellationToken ct) =>
        {
            var result = await service.UnassignPowerUnitFromDispersionOrderLegacyAsync(companyId, orderId, user, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("ExecutiveBi_UnassignPowerUnitFromDispersionOrderLegacy");

        group.MapGet("/trip-dispersion-orders/{orderId:int}/suat-payload", async (
            int orderId,
            [FromQuery] int companyId,
            IExecutiveBiService service,
            CancellationToken ct) =>
        {
            var result = await service.GetTripDispersionSuatRequestJsonLegacyAsync(companyId, orderId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("ExecutiveBi_GetTripDispersionSuatPayloadLegacy");
    }
}
