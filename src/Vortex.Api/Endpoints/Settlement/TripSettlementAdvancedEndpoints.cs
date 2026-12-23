using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;

namespace Vortex.Api.Endpoints.Settlement;

public static class TripSettlementAdvancedEndpoints
{
    public static IEndpointRouteBuilder MapTripSettlementAdvancedEndpoints(this IEndpointRouteBuilder app)
    {
        var tripSettlementGroup = app.MapGroup("/api/v1/trip-settlements").WithTags("TripSettlements");

        tripSettlementGroup.MapGet("/drivers", async (int? employeeId, string? status, ITripSettlementAdvancedService service, CancellationToken ct) =>
        {
            var result = await service.GetTripSettlementsAsync(employeeId, status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("TripSettlements_GetDrivers");

        tripSettlementGroup.MapGet("/drivers/{id:int}", async (int id, ITripSettlementAdvancedService service, CancellationToken ct) =>
        {
            var result = await service.GetTripSettlementByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("TripSettlements_GetDriverById");

        tripSettlementGroup.MapPost("/drivers", async (CreateTripSettlementMasterRequest request, ITripSettlementAdvancedService service, CancellationToken ct) =>
        {
            var result = await service.CreateTripSettlementAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/trip-settlements/drivers/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("TripSettlements_CreateDriver");

        tripSettlementGroup.MapPost("/drivers/{id:int}/authorize", async (int id, AuthorizeTripSettlementRequest request, ITripSettlementAdvancedService service, CancellationToken ct) =>
        {
            var result = await service.AuthorizeTripSettlementAsync(id, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("TripSettlements_AuthorizeDriver");

        tripSettlementGroup.MapPost("/drivers/{id:int}/reopen", async (int id, RequestSettlementReopeningRequest request, ITripSettlementAdvancedService service, CancellationToken ct) =>
        {
            var result = await service.RequestSettlementReopeningAsync(id, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("TripSettlements_ReopenDriver");

        tripSettlementGroup.MapGet("/partners", async (int? partnerVendorId, ITripSettlementAdvancedService service, CancellationToken ct) =>
        {
            var result = await service.GetPartnerSettlementsAsync(partnerVendorId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("TripSettlements_GetPartners");

        tripSettlementGroup.MapGet("/partners/{id:int}", async (int id, ITripSettlementAdvancedService service, CancellationToken ct) =>
        {
            var result = await service.GetPartnerSettlementByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("TripSettlements_GetPartnerById");

        tripSettlementGroup.MapPost("/partners", async (CreatePartnerSettlementRequest request, ITripSettlementAdvancedService service, CancellationToken ct) =>
        {
            var result = await service.CreatePartnerSettlementAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/trip-settlements/partners/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("TripSettlements_CreatePartner");

        tripSettlementGroup.MapPost("/partners/{id:int}/authorize", async (int id, AuthorizePartnerSettlementRequest request, ITripSettlementAdvancedService service, CancellationToken ct) =>
        {
            var result = await service.AuthorizePartnerSettlementAsync(id, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("TripSettlements_AuthorizePartner");

        tripSettlementGroup.MapGet("/dashboard-summary", async (ITripSettlementAdvancedService service, CancellationToken ct) =>
        {
            var result = await service.GetDashboardSummaryAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("TripSettlements_GetDashboardSummary");

        return app;
    }
}
