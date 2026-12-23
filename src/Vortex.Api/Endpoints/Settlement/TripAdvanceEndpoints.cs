using Vortex.Application.Tenancy;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Common.Results;

namespace Vortex.Api.Endpoints.Settlement;

public static partial class TripAdvanceEndpoints
{
    public static IEndpointRouteBuilder MapTripAdvanceEndpoints(this IEndpointRouteBuilder app)
    {
        var tripAdvanceGroup = app.MapGroup("/api/v1/trip-advances").WithTags("Trip Advances & Expense Vouchers (Phase 29)");

        tripAdvanceGroup.MapGet("/summary", async (
            int? companyId, ITenantContext tenantContext,
            ITripAdvanceService service,
            CancellationToken ct) =>
        {
            var compId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetDashboardSummaryAsync(compId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetTripAdvanceSummary");

        tripAdvanceGroup.MapGet("/requests", async (
            int? companyId, ITenantContext tenantContext,
            string? status,
            int? page,
            int? pageSize,
            ITripAdvanceService service,
            CancellationToken ct) =>
        {
            var compId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetAdvanceRequestsAsync(compId, status, page ?? 1, pageSize ?? 20, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetTripAdvanceRequests");

        tripAdvanceGroup.MapGet("/requests/{id:int}", async (
            int id,
            int? companyId, ITenantContext tenantContext,
            ITripAdvanceService service,
            CancellationToken ct) =>
        {
            var compId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetAdvanceRequestByIdAsync(id, compId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result);
        }).WithName("GetTripAdvanceRequestById");

        tripAdvanceGroup.MapPost("/requests", async (
            CreateTripAdvanceRequestDto dto,
            int? companyId, ITenantContext tenantContext,
            string? user,
            ITripAdvanceService service,
            IValidator<CreateTripAdvanceRequestDto> validator,
            CancellationToken ct) =>
        {
            var valResult = await validator.ValidateAsync(dto, ct);
            if (!valResult.IsValid)
                return Results.ValidationProblem(valResult.ToDictionary());

            var compId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.CreateAdvanceRequestAsync(compId, dto, user ?? "OPERADOR", ct);
            return result.IsSuccess ? Results.Created($"/api/v1/trip-advances/requests/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("CreateTripAdvanceRequest");

        tripAdvanceGroup.MapPost("/requests/{id:int}/authorize", async (
            int id,
            AuthorizeTripAdvanceRequestDto dto,
            int? companyId, ITenantContext tenantContext,
            ITripAdvanceService service,
            IValidator<AuthorizeTripAdvanceRequestDto> validator,
            CancellationToken ct) =>
        {
            var valResult = await validator.ValidateAsync(dto, ct);
            if (!valResult.IsValid)
                return Results.ValidationProblem(valResult.ToDictionary());

            var compId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.AuthorizeAdvanceRequestAsync(id, compId, dto, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("AuthorizeTripAdvanceRequest");

        tripAdvanceGroup.MapPost("/disbursements", async (
            RegisterElectronicDisbursementDto dto,
            int? companyId, ITenantContext tenantContext,
            ITripAdvanceService service,
            IValidator<RegisterElectronicDisbursementDto> validator,
            CancellationToken ct) =>
        {
            var valResult = await validator.ValidateAsync(dto, ct);
            if (!valResult.IsValid)
                return Results.ValidationProblem(valResult.ToDictionary());

            var compId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.DisburseAdvanceAsync(compId, dto, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/trip-advances/disbursements/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("DisburseTripAdvance");

        tripAdvanceGroup.MapGet("/presets", async (
            int? companyId, ITenantContext tenantContext,
            string? vehicleConfig,
            int? page,
            int? pageSize,
            ITripAdvanceService service,
            CancellationToken ct) =>
        {
            var compId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetPresetRatesAsync(compId, vehicleConfig, page ?? 1, pageSize ?? 20, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetTripAdvancePresets");

        tripAdvanceGroup.MapPost("/presets", async (
            CreateTripAdvancePresetRateDto dto,
            int? companyId, ITenantContext tenantContext,
            string? user,
            ITripAdvanceService service,
            IValidator<CreateTripAdvancePresetRateDto> validator,
            CancellationToken ct) =>
        {
            var valResult = await validator.ValidateAsync(dto, ct);
            if (!valResult.IsValid)
                return Results.ValidationProblem(valResult.ToDictionary());

            var compId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.CreatePresetRateAsync(compId, dto, user ?? "ADMIN", ct);
            return result.IsSuccess ? Results.Created($"/api/v1/trip-advances/presets/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("CreateTripAdvancePresetRate");

        tripAdvanceGroup.MapGet("/vouchers", async (
            int? companyId, ITenantContext tenantContext,
            int? advanceId,
            string? reviewStatus,
            int? page,
            int? pageSize,
            ITripAdvanceService service,
            CancellationToken ct) =>
        {
            var compId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetExpenseVouchersAsync(compId, advanceId, reviewStatus, page ?? 1, pageSize ?? 20, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetTripExpenseVouchers");

        tripAdvanceGroup.MapPost("/vouchers", async (
            RegisterExpenseVoucherDto dto,
            int? companyId, ITenantContext tenantContext,
            string? user,
            ITripAdvanceService service,
            IValidator<RegisterExpenseVoucherDto> validator,
            CancellationToken ct) =>
        {
            var valResult = await validator.ValidateAsync(dto, ct);
            if (!valResult.IsValid)
                return Results.ValidationProblem(valResult.ToDictionary());

            var compId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.CreateExpenseVoucherAsync(compId, dto, user ?? "OPERADOR", ct);
            return result.IsSuccess ? Results.Created($"/api/v1/trip-advances/vouchers/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("RegisterTripExpenseVoucher");

        tripAdvanceGroup.MapPost("/vouchers/{id:int}/review", async (
            int id,
            ReviewExpenseVoucherDto dto,
            int? companyId, ITenantContext tenantContext,
            ITripAdvanceService service,
            IValidator<ReviewExpenseVoucherDto> validator,
            CancellationToken ct) =>
        {
            var valResult = await validator.ValidateAsync(dto, ct);
            if (!valResult.IsValid)
                return Results.ValidationProblem(valResult.ToDictionary());

            var compId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.ReviewExpenseVoucherAsync(id, compId, dto, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("ReviewTripExpenseVoucher");

        tripAdvanceGroup.MapPost("/requests/{id:int}/liquidate", async (
            int id,
            int? companyId, ITenantContext tenantContext,
            string? settledBy,
            string? action,
            string? notes,
            ITripAdvanceService service,
            CancellationToken ct) =>
        {
            var compId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GenerateLiquidationBalanceAsync(id, compId, settledBy ?? "AUDITOR", action ?? "SALDADO_EXACTO", notes, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("LiquidateTripAdvance");

        tripAdvanceGroup.MapGet("/requests/{id:int}/liquidation", async (
            int id,
            int? companyId, ITenantContext tenantContext,
            ITripAdvanceService service,
            CancellationToken ct) =>
        {
            var compId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetLiquidationBalanceByAdvanceIdAsync(id, compId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result);
        }).WithName("GetTripAdvanceLiquidation");

        tripAdvanceGroup.MapAnticiposComplementosAutorizaLegacyEndpoints();
        tripAdvanceGroup.MapAnticiposComplementosAutorizaUsuarioLegacyEndpoints();
        MapD01198AdvancesReportLegacyParity(tripAdvanceGroup);
        MapD01199ShipmentsAndTravelDepositsLegacyParity(tripAdvanceGroup);
        MapWave03ViaticosBalancesLegacyParity(tripAdvanceGroup);
        MapWave04ViaticosWorkflowEndpoints(tripAdvanceGroup);
        MapWave07ViaticosPickEndpoints(tripAdvanceGroup);

        MapWave09TripAdvancePickEndpoints(tripAdvanceGroup);
        MapWave11TripAdvancePickEndpoints(tripAdvanceGroup);
        MapWave12TripAdvancePickEndpoints(tripAdvanceGroup);
        MapWave14TripAdvancePickEndpoints(tripAdvanceGroup);
        MapWave15TripAdvanceOtherEndpoints(tripAdvanceGroup);
        MapWave16TripAdvanceOtherEndpoints(tripAdvanceGroup);
        MapWave17TripAdvanceOtherEndpoints(tripAdvanceGroup);

        return app;
    }

    private static int ResolveCompanyId(int? companyId, ITenantContext ctx) =>
        companyId.HasValue && companyId.Value > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
