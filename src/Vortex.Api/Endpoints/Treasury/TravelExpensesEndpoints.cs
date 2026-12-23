using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Domain.Entities;

namespace Vortex.Api.Endpoints.Treasury;

public static partial class TravelExpensesEndpoints
{
    public static IEndpointRouteBuilder MapTravelExpensesEndpoints(this IEndpointRouteBuilder app)
    {
        var travelExpensesGroup = app.MapGroup("/api/v1/travel-expenses").WithTags("TravelExpenses");

        travelExpensesGroup.MapGet("/advances", async (int? page, int? pageSize, TravelExpenseStatus? status, string? employee, ITravelExpenseService service, CancellationToken ct) =>
        {
            var result = await service.GetAdvancesPagedAsync(page ?? 1, pageSize ?? 20, status, employee, ct);
            return Results.Ok(result);
        }).WithName("TravelExpenses_GetAdvancesPaged");

        travelExpensesGroup.MapGet("/advances/{id:int}", async (int id, ITravelExpenseService service, CancellationToken ct) =>
        {
            var result = await service.GetAdvanceByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("TravelExpenses_GetAdvanceById");

        travelExpensesGroup.MapPost("/advances", async (CreateTravelExpenseAdvanceRequest request, ITravelExpenseService service, CancellationToken ct) =>
        {
            var result = await service.CreateAdvanceAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/travel-expenses/advances/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("TravelExpenses_CreateAdvance");

        travelExpensesGroup.MapPost("/advances/{id:int}/authorize", async (int id, AuthorizeTravelExpenseAdvanceRequest request, ITravelExpenseService service, CancellationToken ct) =>
        {
            var result = await service.AuthorizeAdvanceAsync(id, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("TravelExpenses_AuthorizeAdvance");

        travelExpensesGroup.MapPost("/advances/{id:int}/disburse", async (int id, CreateTravelExpenseDisbursementRequest request, ITravelExpenseService service, CancellationToken ct) =>
        {
            var result = await service.DisburseAdvanceAsync(id, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("TravelExpenses_DisburseAdvance");

        travelExpensesGroup.MapPost("/advances/{id:int}/vouchers", async (int id, RegisterTravelExpenseVoucherRequest request, ITravelExpenseService service, CancellationToken ct) =>
        {
            var result = await service.CreateExpenseVoucherAsync(id, request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/travel-expenses/vouchers/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("TravelExpenses_RegisterVoucher");

        travelExpensesGroup.MapPost("/vouchers/{id:int}/review-operational", async (int id, VerifyVoucherOperationalRequest request, ITravelExpenseService service, CancellationToken ct) =>
        {
            var result = await service.ReviewOperationalVoucherAsync(id, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("TravelExpenses_ReviewOperationalVoucher");

        travelExpensesGroup.MapPost("/vouchers/{id:int}/review-accounting", async (int id, VerifyVoucherAccountingRequest request, ITravelExpenseService service, CancellationToken ct) =>
        {
            var result = await service.ReviewAccountingVoucherAsync(id, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("TravelExpenses_ReviewAccountingVoucher");

        travelExpensesGroup.MapPost("/advances/{id:int}/liquidate", async (int id, LiquidateTravelExpenseAdvanceRequest request, ITravelExpenseService service, CancellationToken ct) =>
        {
            var result = await service.LiquidateAdvanceAsync(id, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("TravelExpenses_LiquidateAdvance");

        travelExpensesGroup.MapGet("/concepts", async (ITravelExpenseService service, CancellationToken ct) =>
        {
            var result = await service.GetConceptPoliciesAsync(ct);
            return Results.Ok(result);
        }).WithName("TravelExpenses_GetConcepts");

        travelExpensesGroup.MapGet("/dashboard-summary", async (ITravelExpenseService service, CancellationToken ct) =>
        {
            var result = await service.GetDashboardSummaryAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("TravelExpenses_GetDashboardSummary");

        MapAbcViaticosLegacyParity(travelExpensesGroup);
        MapAbcViaticosGastosLegacyParity(travelExpensesGroup);

        return app;
    }
}
