using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.Settlement.DTOs;
using Vortex.Application.Features.Settlement.Services;

namespace Vortex.Api.Endpoints.Settlement;

public static partial class TripSettlementEndpoints
{
    public static IEndpointRouteBuilder MapTripSettlementEndpoints(this IEndpointRouteBuilder app)
    {
        var settlementTripsGroup = app.MapGroup("/api/v1/settlement/trips")
            .WithTags("Settlement - Liquidación de Viajes");

        settlementTripsGroup.MapGet("/", async (
            int? companyId,
            string? status,
            ISettlementService service,
            CancellationToken ct) =>
        {
            var result = await service.GetSettlementsAsync(companyId, status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetSettlements");

        settlementTripsGroup.MapGet("/{id:int}", async (
            int id,
            ISettlementService service,
            CancellationToken ct) =>
        {
            var result = await service.GetSettlementByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result);
        }).WithName("GetSettlementById");

        settlementTripsGroup.MapPost("/", async (
            CreateTripSettlementRequest request,
            ISettlementService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateSettlementAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/settlement/trips/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("CreateSettlement");

        settlementTripsGroup.MapPost("/{id:int}/expenses", async (
            int id,
            AddSettlementExpenseRequest request,
            ISettlementService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateExpenseAsync(id, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("AddSettlementExpense");

        settlementTripsGroup.MapPost("/{id:int}/advances", async (
            int id,
            AddSettlementAdvanceRequest request,
            ISettlementService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateAdvanceAsync(id, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("AddSettlementAdvance");

        settlementTripsGroup.MapPost("/{id:int}/authorize", async (
            int id,
            AuthorizeSettlementRequest request,
            ISettlementService service,
            CancellationToken ct) =>
        {
            var result = await service.AuthorizeSettlementAsync(id, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("AuthorizeSettlement");

        settlementTripsGroup.MapPost("/{id:int}/pay", async (
            int id,
            string bankDepositReference,
            ISettlementService service,
            CancellationToken ct) =>
        {
            var result = await service.PaySettlementAsync(id, bankDepositReference, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("PaySettlement");

        settlementTripsGroup.MapPost("/{id:int}/audit-fuel", async (
            int id,
            decimal? fuelPricePerLiter,
            ISettlementService service,
            CancellationToken ct) =>
        {
            var result = await service.AuditSettlementFuelAsync(id, fuelPricePerLiter ?? 24.50m, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("AuditSettlementFuel");

        var settlementFuelGroup = app.MapGroup("/api/v1/settlement/fuel")
            .WithTags("Settlement - Control de Combustible (Diésel)");

        settlementFuelGroup.MapGet("/", async (
            int? companyId,
            int? unitId,
            ISettlementService service,
            CancellationToken ct) =>
        {
            var result = await service.GetFuelLoadsAsync(companyId, unitId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetFuelLoads");

        settlementFuelGroup.MapGet("/{id:int}", async (
            int id,
            ISettlementService service,
            CancellationToken ct) =>
        {
            var result = await service.GetFuelLoadByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result);
        }).WithName("GetFuelLoadById");

        settlementFuelGroup.MapPost("/", async (
            CreateFuelLoadRequest request,
            ISettlementService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateFuelLoadAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/settlement/fuel/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("CreateFuelLoad");

        MapD01125FuelAuditLegacyParity(settlementFuelGroup);

        return app;
    }
}
