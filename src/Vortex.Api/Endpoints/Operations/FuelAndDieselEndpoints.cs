using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Domain.Entities;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static partial class FuelAndDieselEndpoints
{
    public static IEndpointRouteBuilder MapFuelAndDieselEndpoints(this IEndpointRouteBuilder app)
    {
        var routeDieselGroup = app.MapGroup("/api/v1/fuel-and-diesel").WithTags("Fuel & Diesel Vouchers");

        routeDieselGroup.MapGet("/summary", async (int? companyId, ITenantContext tenantContext, IFuelAndDieselService service, CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetSummaryKpisAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("FuelAndDiesel_GetSummary");

        routeDieselGroup.MapGet("/vouchers", async (int? companyId, string? filtro, string? unitCode, int? driverId, FuelVoucherStatus? status, ITenantContext tenantContext, IFuelAndDieselService service, CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var filter = new FuelVoucherFilterDto(filtro, unitCode, driverId, status);
            var result = await service.GetFuelVouchersAsync(cid, filter, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("FuelAndDiesel_GetVouchers");

        routeDieselGroup.MapGet("/vouchers/{id:int}", async (int id, int? companyId, ITenantContext tenantContext, IFuelAndDieselService service, CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetFuelVoucherByIdAsync(cid, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("FuelAndDiesel_GetVoucherById");

        routeDieselGroup.MapPost("/vouchers", async (CreateFuelVoucherDto request, ITenantContext tenantContext, IFuelAndDieselService service, CancellationToken ct) =>
        {
            var adjusted = request with { CompanyId = ResolveCompanyId(request.CompanyId, tenantContext) };
            var result = await service.CreateFuelVoucherAsync(adjusted, tenantContext.CurrentUser ?? "SYSTEM", ct);
            return result.IsSuccess ? Results.Created($"/api/v1/fuel-and-diesel/vouchers/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("FuelAndDiesel_CreateVoucher");

        routeDieselGroup.MapPost("/vouchers/{id:int}/authorize", async (int id, AuthorizeFuelVoucherDto request, ITenantContext tenantContext, IFuelAndDieselService service, CancellationToken ct) =>
        {
            var reqWithId = request with { VoucherId = id };
            var result = await service.AuthorizeFuelVoucherAsync(reqWithId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("FuelAndDiesel_AuthorizeVoucher");

        routeDieselGroup.MapPost("/vouchers/{id:int}/cancel", async (int id, CancelFuelVoucherDto request, ITenantContext tenantContext, IFuelAndDieselService service, CancellationToken ct) =>
        {
            var reqWithId = request with { VoucherId = id };
            var result = await service.CancelFuelVoucherAsync(reqWithId, ct);
            return result.IsSuccess ? Results.Ok(new { success = true }) : Results.BadRequest(result.Error);
        }).WithName("FuelAndDiesel_CancelVoucher");

        routeDieselGroup.MapGet("/charges", async (int? companyId, string? filtro, string? unitCode, int? stationId, FuelChargeStatus? status, ITenantContext tenantContext, IFuelAndDieselService service, CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var filter = new FuelChargeFilterDto(filtro, unitCode, stationId, status);
            var result = await service.GetFuelChargesAsync(cid, filter, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("FuelAndDiesel_GetCharges");

        routeDieselGroup.MapPost("/charges", async (RegisterFuelChargeDto request, ITenantContext tenantContext, IFuelAndDieselService service, CancellationToken ct) =>
        {
            var adjusted = request with { CompanyId = ResolveCompanyId(request.CompanyId, tenantContext) };
            var result = await service.CreateFuelChargeAsync(adjusted, tenantContext.CurrentUser ?? "SYSTEM", ct);
            return result.IsSuccess ? Results.Created($"/api/v1/fuel-and-diesel/charges/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("FuelAndDiesel_RegisterCharge");

        routeDieselGroup.MapGet("/layouts", async (int? companyId, ITenantContext tenantContext, IFuelAndDieselService service, CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetFuelLayoutBatchesAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("FuelAndDiesel_GetLayoutBatches");

        routeDieselGroup.MapPost("/layouts/import", async (ImportFuelLayoutBatchDto request, ITenantContext tenantContext, IFuelAndDieselService service, CancellationToken ct) =>
        {
            var result = await service.ImportFuelLayoutBatchAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/fuel-and-diesel/layouts/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("FuelAndDiesel_ImportLayout");

        routeDieselGroup.MapGet("/reconciliations", async (int? companyId, ITenantContext tenantContext, IFuelAndDieselService service, CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetReconciliationsAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("FuelAndDiesel_GetReconciliations");

        routeDieselGroup.MapPost("/reconcile", async (ReconcileFuelChargeDto request, ITenantContext tenantContext, IFuelAndDieselService service, CancellationToken ct) =>
        {
            var result = await service.ReconcileFuelChargeAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("FuelAndDiesel_ReconcileCharge");

        routeDieselGroup.MapPost("/disperse-settlement", async (DisperseFuelToSettlementDto request, ITenantContext tenantContext, IFuelAndDieselService service, CancellationToken ct) =>
        {
            var result = await service.DisperseChargesToSettlementAsync(request, ct);
            return result.IsSuccess ? Results.Ok(new { dispersedCount = result.Value }) : Results.BadRequest(result.Error);
        }).WithName("FuelAndDiesel_DisperseToSettlement");

        routeDieselGroup.MapGet("/stations", async (int? companyId, bool? activeOnly, ITenantContext tenantContext, IFuelAndDieselService service, CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetFuelStationsAsync(cid, activeOnly, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("FuelAndDiesel_GetStations");

        routeDieselGroup.MapPost("/stations", async (CreateFuelStationDto request, ITenantContext tenantContext, IFuelAndDieselService service, CancellationToken ct) =>
        {
            var adjusted = request with { CompanyId = ResolveCompanyId(request.CompanyId, tenantContext) };
            var result = await service.CreateFuelStationAsync(adjusted, tenantContext.CurrentUser ?? "SYSTEM", ct);
            return result.IsSuccess ? Results.Created($"/api/v1/fuel-and-diesel/stations/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("FuelAndDiesel_CreateStation");

        routeDieselGroup.MapPut("/stations/{id:int}", async (int id, int? companyId, CreateFuelStationDto request, ITenantContext tenantContext, IFuelAndDieselService service, CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId ?? request.CompanyId, tenantContext);
            var result = await service.UpdateFuelStationAsync(cid, id, request, tenantContext.CurrentUser ?? "SYSTEM", ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("FuelAndDiesel_UpdateStation");

        routeDieselGroup.MapPost("/charges/calculate-tax", async (
            int? companyId,
            DateTime? referenceDate,
            string? fuelType,
            FuelTaxBreakdownInputDto input,
            ITenantContext tenantContext,
            IFuelAndDieselService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.CalculateFuelTaxBreakdownAsync(cid, referenceDate ?? DateTime.UtcNow, fuelType ?? "Diesel", input, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FuelAndDiesel_CalculateTaxBreakdown");

        routeDieselGroup.MapPost("/charges/legacy", async (
            SaveLegacyDieselChargeRequest request,
            int? companyId,
            ITenantContext tenantContext,
            IFuelAndDieselService service,
            CancellationToken ct) =>
        {
            var adjusted = request with
            {
                CompanyId = ResolveCompanyId(request.CompanyId > 0 ? request.CompanyId : companyId, tenantContext),
                RecordedBy = tenantContext.CurrentUser ?? request.RecordedBy
            };
            var result = await service.SaveLegacyDieselChargeAsync(adjusted, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FuelAndDiesel_SaveLegacyCharge");

        routeDieselGroup.MapDelete("/charges/legacy/{chargeId:int}", async (
            int chargeId,
            int? companyId,
            ITenantContext tenantContext,
            IFuelAndDieselService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.DeleteLegacyDieselChargeAsync(cid, chargeId, tenantContext.CurrentUser ?? "SYSTEM", ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("FuelAndDiesel_DeleteLegacyCharge");

        routeDieselGroup.MapGet("/charges/by-trip", async (
            int? tripId,
            string? tripFolio,
            int? companyId,
            ITenantContext tenantContext,
            IFuelAndDieselService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetTripLogDieselChargesWithGpsAsync(cid, tripId, tripFolio, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FuelAndDiesel_GetTripLogChargesWithGps");

        MapPurchaseCostingParityEndpoints(routeDieselGroup);
        MapDieselPricingParityEndpoints(routeDieselGroup);
        routeDieselGroup.MapFuelDispensingStationsLegacyEndpoints();
        MapD01114ValeDieselParity(routeDieselGroup);
        MapD01194DieselReportLegacyParity(routeDieselGroup);

        return app;
    }

    private static int ResolveCompanyId(int? companyId, ITenantContext ctx) =>
        companyId.HasValue && companyId.Value > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
