using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.FuelDiesel.DTOs;
using Vortex.Application.Features.FuelDiesel.Services;

namespace Vortex.Api.Endpoints.Operations;

public static partial class FuelDieselEndpoints
{
    public static IEndpointRouteBuilder MapFuelDieselEndpoints(this IEndpointRouteBuilder app)
    {
        var fuelDieselGroup = app.MapGroup("/api/v1/fuel-diesel").WithTags("FuelDiesel");

        fuelDieselGroup.MapGet("/kpis", async (
            IFuelDieselService service,
            CancellationToken ct) =>
        {
            var kpis = await service.GetSummaryKpisAsync(ct);
            return Results.Ok(kpis);
        }).WithName("FuelDiesel_GetKpis");

        fuelDieselGroup.MapGet("/vouchers", async (
            [FromQuery] string? status,
            [FromQuery] string? vehicleCode,
            [FromQuery] int? driverId,
            IFuelDieselService service,
            CancellationToken ct) =>
        {
            var list = await service.GetVouchersAsync(status, vehicleCode, driverId, ct);
            return Results.Ok(list);
        }).WithName("FuelDiesel_GetVouchers");

        fuelDieselGroup.MapGet("/vouchers/{id:int}", async (
            int id,
            IFuelDieselService service,
            CancellationToken ct) =>
        {
            var voucher = await service.GetVoucherByIdAsync(id, ct);
            return voucher != null ? Results.Ok(voucher) : Results.NotFound(new { error = "Vale no encontrado" });
        }).WithName("FuelDiesel_GetVoucherById");

        fuelDieselGroup.MapPost("/vouchers", async (
            [FromBody] CreateFuelDispatchVoucherRequest request,
            IFuelDieselService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateVoucherAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/fuel-diesel/vouchers/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FuelDiesel_CreateVoucher");

        fuelDieselGroup.MapPut("/vouchers/authorize", async (
            [FromBody] AuthorizeFuelVoucherRequest request,
            IFuelDieselService service,
            CancellationToken ct) =>
        {
            var result = await service.AuthorizeVoucherAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FuelDiesel_AuthorizeVoucher");

        fuelDieselGroup.MapPut("/vouchers/{id:int}/cancel", async (
            int id,
            [FromQuery] string cancelledBy,
            [FromQuery] string reason,
            IFuelDieselService service,
            CancellationToken ct) =>
        {
            var result = await service.CancelVoucherAsync(id, cancelledBy, reason, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FuelDiesel_CancelVoucher");

        fuelDieselGroup.MapGet("/loadings", async (
            [FromQuery] string? status,
            [FromQuery] string? tripFolio,
            IFuelDieselService service,
            CancellationToken ct) =>
        {
            var list = await service.GetLoadingEventsAsync(status, tripFolio, ct);
            return Results.Ok(list);
        }).WithName("FuelDiesel_GetLoadings");

        fuelDieselGroup.MapPost("/loadings", async (
            [FromBody] RegisterFuelLoadingEventRequest request,
            IFuelDieselService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateLoadingEventAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/fuel-diesel/loadings/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FuelDiesel_RegisterLoading");

        fuelDieselGroup.MapGet("/stations", async (
            [FromQuery] bool? onlyActive,
            IFuelDieselService service,
            CancellationToken ct) =>
        {
            var list = await service.GetGasStationsAsync(onlyActive, ct);
            return Results.Ok(list);
        }).WithName("FuelDiesel_GetStations");

        fuelDieselGroup.MapPost("/stations", async (
            [FromBody] CreateGasStationRequest request,
            IFuelDieselService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateGasStationAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/fuel-diesel/stations/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FuelDiesel_CreateStation");

        fuelDieselGroup.MapGet("/agreements", async (
            [FromQuery] int? gasStationId,
            IFuelDieselService service,
            CancellationToken ct) =>
        {
            var list = await service.GetPriceAgreementsAsync(gasStationId, ct);
            return Results.Ok(list);
        }).WithName("FuelDiesel_GetAgreements");

        fuelDieselGroup.MapPost("/agreements", async (
            [FromBody] CreatePriceAgreementRequest request,
            IFuelDieselService service,
            CancellationToken ct) =>
        {
            var result = await service.CreatePriceAgreementAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/fuel-diesel/agreements/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FuelDiesel_CreateAgreement");

        fuelDieselGroup.MapGet("/conciliations", async (
            [FromQuery] string? matchStatus,
            IFuelDieselService service,
            CancellationToken ct) =>
        {
            var list = await service.GetConciliationMatchesAsync(matchStatus, ct);
            return Results.Ok(list);
        }).WithName("FuelDiesel_GetConciliations");

        fuelDieselGroup.MapPost("/conciliations", async (
            [FromBody] ConciliateFuelInvoiceRequest request,
            IFuelDieselService service,
            CancellationToken ct) =>
        {
            var result = await service.ConciliateInvoiceAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/fuel-diesel/conciliations/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FuelDiesel_ConciliateInvoice");

        fuelDieselGroup.MapPost("/conciliations/pass-cxp", async (
            [FromBody] PassToAccountsPayableRequest request,
            IFuelDieselService service,
            CancellationToken ct) =>
        {
            var result = await service.PassToAccountsPayableAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FuelDiesel_PassToCxp");

        fuelDieselGroup.MapGet("/telemetry-ecm", async (
            [FromQuery] string? vehicleCode,
            [FromQuery] string? tripFolio,
            IFuelDieselService service,
            CancellationToken ct) =>
        {
            var list = await service.GetTelemetryComparisonsAsync(vehicleCode, tripFolio, ct);
            return Results.Ok(list);
        }).WithName("FuelDiesel_GetTelemetryEcm");

        fuelDieselGroup.MapPost("/telemetry-ecm", async (
            [FromBody] RegisterEcmTelemetryComparisonRequest request,
            IFuelDieselService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateEcmComparisonAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/fuel-diesel/telemetry-ecm/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FuelDiesel_RegisterEcmTelemetry");

        MapHondaTariffLegacyParityEndpoints(fuelDieselGroup);
        MapD01114V2AndExternalParity(fuelDieselGroup);
        MapD01126SelfConsumptionLegacyParity(fuelDieselGroup);
        MapD01129YardFuelSelfConsumptionEndpoints(fuelDieselGroup);
        MapD01142FuelCxPReconciliationEndpoints(fuelDieselGroup);
        MapD01143DieselCxPAndInvoiceLegacyParity(fuelDieselGroup);
        MapD01147FuelChargeConfirmationLegacyParity(fuelDieselGroup);
        MapD01148SelfConsumptionTransferConfirmationLegacyParity(fuelDieselGroup);
        MapD01153ReeferEfficiencyDetailLegacyParity(fuelDieselGroup);
        MapD01155YardDispenserAuditLegacyParity(fuelDieselGroup);
        MapWave04FuelAndUreaEndpoints(fuelDieselGroup);
        MapWave07FuelAgreementPickEndpoints(fuelDieselGroup);
        MapWave08FuelPickEndpoints(fuelDieselGroup);
        MapWave09FuelPickEndpoints(fuelDieselGroup);
        MapWave10FuelPickEndpoints(fuelDieselGroup);
        MapWave15FuelDieselOtherEndpoints(fuelDieselGroup);
        MapWave16FuelDieselOtherEndpoints(fuelDieselGroup);

        return app;
    }
}
