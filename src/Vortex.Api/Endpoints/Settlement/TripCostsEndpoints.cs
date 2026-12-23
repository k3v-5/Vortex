using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Settlement;

public static partial class TripCostsEndpoints
{
    public static IEndpointRouteBuilder MapTripCostsEndpoints(this IEndpointRouteBuilder app)
    {
        var tripCostsGroup = app.MapGroup("/api/v1/trip-costs").WithTags("TripCosts");

        tripCostsGroup.MapGet("/summary", async (int? companyId, ITenantContext tenantContext, ITripProfitabilityService service, CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetTripCostsSummaryAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("TripCosts_GetSummary");

        tripCostsGroup.MapGet("/parameters", async (int? companyId, ITenantContext tenantContext, ITripProfitabilityService service, CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetCostParametersAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("TripCosts_GetParameters");

        tripCostsGroup.MapPost("/parameters", async (int? companyId, SaveTripCostParametersDto dto, ITenantContext tenantContext, ITripProfitabilityService service, CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.UpdateCostParametersAsync(cid, dto, "admin", ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("TripCosts_SaveParameters");

        tripCostsGroup.MapGet("/matrices", async (int? companyId, ITenantContext tenantContext, ITripProfitabilityService service, CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetCostMatricesAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("TripCosts_GetMatrices");

        tripCostsGroup.MapPost("/matrices", async (int? companyId, SaveTripCostMatrixDto dto, ITenantContext tenantContext, ITripProfitabilityService service, CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.UpdateCostMatrixAsync(cid, dto, "admin", ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("TripCosts_SaveMatrix");

        tripCostsGroup.MapDelete("/matrices/{id:int}", async (int id, int? companyId, ITenantContext tenantContext, ITripProfitabilityService service, CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.DeleteCostMatrixAsync(cid, id, "admin", ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("TripCosts_DeleteMatrix");

        tripCostsGroup.MapGet("/closure-types", async (int? companyId, ITenantContext tenantContext, ITripProfitabilityService service, CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetClosureTypesAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("TripCosts_GetClosureTypes");

        tripCostsGroup.MapPost("/closure-types", async (int? companyId, SaveTripClosureTypeDto dto, ITenantContext tenantContext, ITripProfitabilityService service, CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.UpdateClosureTypeAsync(cid, dto, "admin", ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("TripCosts_SaveClosureType");

        tripCostsGroup.MapGet("/pending-tariff", async (int? companyId, ITenantContext tenantContext, ITripProfitabilityService service, CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetPendingTariffTripsAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("TripCosts_GetPendingTariffTrips");

        tripCostsGroup.MapGet("/trips", async (int? companyId, ITenantContext tenantContext, ITripProfitabilityService service, CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetAllTripsProfitabilityAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("TripCosts_GetAllTrips");

        tripCostsGroup.MapGet("/trips/{id:int}", async (int id, int? companyId, ITenantContext tenantContext, ITripProfitabilityService service, CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetTripProfitabilityByIdAsync(cid, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("TripCosts_GetTripById");

        tripCostsGroup.MapPost("/calculate", async (int? companyId, CalculateTripProfitabilityRequestDto request, ITenantContext tenantContext, ITripProfitabilityService service, CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.CalculateAndRegisterTripProfitabilityAsync(cid, request, "admin", ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("TripCosts_Calculate");

        tripCostsGroup.MapPost("/close", async (int? companyId, RegisterTripClosureRequestDto request, ITenantContext tenantContext, ITripProfitabilityService service, CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.CreateTripClosureAsync(cid, request, "admin", ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("TripCosts_CloseTrip");

        tripCostsGroup.MapPost("/audit", async (int? companyId, AuditTripFinancialsRequestDto request, ITenantContext tenantContext, ITripProfitabilityService service, CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.AuditTripFinancialsAsync(cid, request, "admin", ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("TripCosts_AuditFinancials");

        tripCostsGroup.MapGet("/audit-logs/{tripFolio}", async (string tripFolio, int? companyId, ITenantContext tenantContext, ITripProfitabilityService service, CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetTripHistoricalLogsAsync(cid, tripFolio, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("TripCosts_GetAuditLogs");

        tripCostsGroup.MapGet("/history", async (string? tripFolio, int? companyId, ITenantContext tenantContext, ITripProfitabilityService service, CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetTripHistoricalLogsAsync(cid, tripFolio ?? string.Empty, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("TripCosts_GetHistory");

        MapLegacyMatricesParityEndpoints(tripCostsGroup);
        MapD01106ClosureTypesLegacyParity(tripCostsGroup);

        return app;
    }

    private static int ResolveCompanyId(int? companyId, ITenantContext ctx) =>
        companyId.HasValue && companyId.Value > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
