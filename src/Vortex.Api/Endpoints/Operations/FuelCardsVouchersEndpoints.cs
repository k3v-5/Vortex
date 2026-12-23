using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;

namespace Vortex.Api.Endpoints.Operations;

public static class FuelCardsVouchersEndpoints
{
    public static IEndpointRouteBuilder MapFuelCardsVouchersEndpoints(this IEndpointRouteBuilder app)
    {
        var fuelVoucherGroup = app.MapGroup("/api/v1/fuel-cards-vouchers").WithTags("Fuel Cards & Diesel Vouchers");

        fuelVoucherGroup.MapGet("/summary", async (IFuelCardAndDieselVoucherService service, CancellationToken ct) =>
        {
            var result = await service.GetSummaryAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FuelCardsVouchers_GetSummary");

        fuelVoucherGroup.MapGet("/cards", async (string? search, string? provider, string? status, int? page, int? pageSize, IFuelCardAndDieselVoucherService service, CancellationToken ct) =>
        {
            var result = await service.GetCardsAsync(search, provider, status, page ?? 1, pageSize ?? 20, ct);
            return Results.Ok(result);
        }).WithName("FuelCards_GetPaged");

        fuelVoucherGroup.MapGet("/cards/{id:int}", async (int id, IFuelCardAndDieselVoucherService service, CancellationToken ct) =>
        {
            var result = await service.GetCardByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("FuelCards_GetById");

        fuelVoucherGroup.MapPost("/cards", async (CreateElectronicFuelCardRequest request, IFuelCardAndDieselVoucherService service, CancellationToken ct) =>
        {
            var result = await service.CreateCardAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/fuel-cards-vouchers/cards/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FuelCards_Create");

        fuelVoucherGroup.MapPut("/cards/{id:int}/assign", async (int id, AssignFuelCardRequest request, IFuelCardAndDieselVoucherService service, CancellationToken ct) =>
        {
            var result = await service.AssignCardAsync(id, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FuelCards_Assign");

        fuelVoucherGroup.MapPut("/cards/{id:int}/status", async (int id, UpdateFuelCardStatusRequest request, IFuelCardAndDieselVoucherService service, CancellationToken ct) =>
        {
            var result = await service.UpdateCardStatusAsync(id, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FuelCards_UpdateStatus");

        fuelVoucherGroup.MapGet("/vouchers", async (string? search, string? status, string? voucherType, int? page, int? pageSize, IFuelCardAndDieselVoucherService service, CancellationToken ct) =>
        {
            var result = await service.GetVouchersAsync(search, status, voucherType, page ?? 1, pageSize ?? 20, ct);
            return Results.Ok(result);
        }).WithName("DieselVouchers_GetPaged");

        fuelVoucherGroup.MapGet("/vouchers/{id:int}", async (int id, IFuelCardAndDieselVoucherService service, CancellationToken ct) =>
        {
            var result = await service.GetVoucherByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("DieselVouchers_GetById");

        fuelVoucherGroup.MapPost("/vouchers", async (CreateDieselFuelVoucherRequest request, IFuelCardAndDieselVoucherService service, CancellationToken ct) =>
        {
            var result = await service.CreateVoucherAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/fuel-cards-vouchers/vouchers/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("DieselVouchers_Create");

        fuelVoucherGroup.MapPost("/vouchers/{id:int}/authorize", async (int id, AuthorizeDieselFuelVoucherRequest request, IFuelCardAndDieselVoucherService service, CancellationToken ct) =>
        {
            var result = await service.AuthorizeVoucherAsync(id, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("DieselVouchers_Authorize");

        fuelVoucherGroup.MapPost("/vouchers/{id:int}/dispatch", async (int id, DispatchDieselFuelVoucherRequest request, IFuelCardAndDieselVoucherService service, CancellationToken ct) =>
        {
            var result = await service.DispatchVoucherAsync(id, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("DieselVouchers_Dispatch");

        fuelVoucherGroup.MapPost("/vouchers/{id:int}/void", async (int id, VoidDieselFuelVoucherRequest request, IFuelCardAndDieselVoucherService service, CancellationToken ct) =>
        {
            var result = await service.VoidVoucherAsync(id, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("DieselVouchers_Void");

        fuelVoucherGroup.MapGet("/reconciliations", async (string? search, string? status, int? page, int? pageSize, IFuelCardAndDieselVoucherService service, CancellationToken ct) =>
        {
            var result = await service.GetReconciliationsAsync(search, status, page ?? 1, pageSize ?? 20, ct);
            return Results.Ok(result);
        }).WithName("FuelReconciliations_GetPaged");

        fuelVoucherGroup.MapPost("/reconciliations", async (CreateFuelDispensationReconciliationRequest request, IFuelCardAndDieselVoucherService service, CancellationToken ct) =>
        {
            var result = await service.CreateReconciliationAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/fuel-cards-vouchers/reconciliations/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FuelReconciliations_Create");

        fuelVoucherGroup.MapGet("/maneuvers", async (string? search, string? status, int? page, int? pageSize, IFuelCardAndDieselVoucherService service, CancellationToken ct) =>
        {
            var result = await service.GetManeuverVouchersAsync(search, status, page ?? 1, pageSize ?? 20, ct);
            return Results.Ok(result);
        }).WithName("ManeuverVouchers_GetPaged");

        fuelVoucherGroup.MapPost("/maneuvers", async (CreateManeuverYardVoucherRequest request, IFuelCardAndDieselVoucherService service, CancellationToken ct) =>
        {
            var result = await service.CreateManeuverVoucherAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/fuel-cards-vouchers/maneuvers/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ManeuverVouchers_Create");

        fuelVoucherGroup.MapPost("/maneuvers/{id:int}/authorize", async (int id, AuthorizeManeuverVoucherRequest request, IFuelCardAndDieselVoucherService service, CancellationToken ct) =>
        {
            var result = await service.AuthorizeManeuverVoucherAsync(id, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ManeuverVouchers_Authorize");

        fuelVoucherGroup.MapGet("/audit-logs", async (string? entityType, int? entityId, int? page, int? pageSize, IFuelCardAndDieselVoucherService service, CancellationToken ct) =>
        {
            var result = await service.GetAuditLogsAsync(entityType, entityId, page ?? 1, pageSize ?? 20, ct);
            return Results.Ok(result);
        }).WithName("FuelCardsVouchers_GetAuditLogs");

        return app;
    }
}
