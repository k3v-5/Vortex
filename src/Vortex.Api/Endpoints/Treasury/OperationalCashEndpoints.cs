namespace Vortex.Api.Endpoints.Treasury;

using Microsoft.AspNetCore.Mvc;
using Vortex.Application.Features.PettyCash.Dtos;
using Vortex.Application.Features.PettyCash.Services;

public static class OperationalCashEndpoints
{
    public static IEndpointRouteBuilder MapOperationalCashEndpoints(this IEndpointRouteBuilder app)
    {
        var operationalCashGroup = app.MapGroup("/api/v1/operational-cash").WithTags("OperationalCash - Caja Chica, Fondos Fijos y Gastos Extraordinarios");

        operationalCashGroup.MapGet("/funds", async (
            IPettyCashAndExpensesService service,
            CancellationToken ct) =>
        {
            var funds = await service.GetFundsAsync(ct);
            return Results.Ok(funds);
        }).WithName("OperationalCash_GetFunds");

        operationalCashGroup.MapGet("/funds/{id:int}", async (
            int id,
            IPettyCashAndExpensesService service,
            CancellationToken ct) =>
        {
            var result = await service.GetFundDetailAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("OperationalCash_GetFundDetail");

        operationalCashGroup.MapPost("/funds", async (
            CreateOrUpdatePettyCashFundPayload payload,
            IPettyCashAndExpensesService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateOrUpdateFundAsync(null, payload, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/operational-cash/funds/{result.Value!.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("OperationalCash_CreateFund");

        operationalCashGroup.MapPut("/funds/{id:int}", async (
            int id,
            CreateOrUpdatePettyCashFundPayload payload,
            IPettyCashAndExpensesService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateOrUpdateFundAsync(id, payload, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("OperationalCash_UpdateFund");

        operationalCashGroup.MapGet("/movements", async (
            [FromQuery] int? fundId,
            IPettyCashAndExpensesService service,
            CancellationToken ct) =>
        {
            var movements = await service.GetMovementsAsync(fundId, ct);
            return Results.Ok(movements);
        }).WithName("OperationalCash_GetMovements");

        operationalCashGroup.MapPost("/movements", async (
            CreatePettyCashMovementPayload payload,
            IPettyCashAndExpensesService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateMovementAsync(payload, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/operational-cash/movements/{result.Value!.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("OperationalCash_CreateMovement");

        operationalCashGroup.MapGet("/movements/{id:int}/vouchers", async (
            int id,
            IPettyCashAndExpensesService service,
            CancellationToken ct) =>
        {
            var vouchers = await service.GetVoucherDetailsAsync(id, ct);
            return Results.Ok(vouchers);
        }).WithName("OperationalCash_GetVouchers");

        operationalCashGroup.MapPost("/movements/{id:int}/vouchers", async (
            int id,
            AddVoucherDetailPayload payload,
            IPettyCashAndExpensesService service,
            CancellationToken ct) =>
        {
            var adjustedPayload = payload with { MovementId = id };
            var result = await service.CreateVoucherDetailAsync(adjustedPayload, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/operational-cash/movements/{id}/vouchers/{result.Value!.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("OperationalCash_AddVoucher");

        operationalCashGroup.MapGet("/extraordinary-expenses", async (
            [FromQuery] string? status,
            IPettyCashAndExpensesService service,
            CancellationToken ct) =>
        {
            var expenses = await service.GetExtraordinaryExpensesAsync(status, ct);
            return Results.Ok(expenses);
        }).WithName("OperationalCash_GetExtraordinaryExpenses");

        operationalCashGroup.MapPost("/extraordinary-expenses", async (
            RegisterExtraordinaryExpensePayload payload,
            IPettyCashAndExpensesService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateExtraordinaryExpenseAsync(payload, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/operational-cash/extraordinary-expenses/{result.Value!.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("OperationalCash_RegisterExtraordinaryExpense");

        operationalCashGroup.MapPost("/authorize", async (
            AuthorizeMovementOrExpensePayload payload,
            IPettyCashAndExpensesService service,
            CancellationToken ct) =>
        {
            var result = await service.AuthorizeTransactionAsync(payload, ct);
            return result.IsSuccess ? Results.Ok(new { success = true }) : Results.BadRequest(new { error = result.Error });
        }).WithName("OperationalCash_AuthorizeTransaction");

        operationalCashGroup.MapPost("/transfer", async (
            InterFundTransferPayload payload,
            IPettyCashAndExpensesService service,
            CancellationToken ct) =>
        {
            var result = await service.ProcessInterFundTransferAsync(payload, ct);
            return result.IsSuccess ? Results.Ok(new { success = true }) : Results.BadRequest(new { error = result.Error });
        }).WithName("OperationalCash_ExecuteInterFundTransfer");

        operationalCashGroup.MapGet("/summary", async (
            IPettyCashAndExpensesService service,
            CancellationToken ct) =>
        {
            var summary = await service.GetSummaryAsync(ct);
            return Results.Ok(summary);
        }).WithName("OperationalCash_GetSummary");

        return app;
    }
}
