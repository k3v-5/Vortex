using System.Linq;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Common.Results;

namespace Vortex.Api.Endpoints.Operations;

public static class FuelManagementEndpoints
{
    public static IEndpointRouteBuilder MapFuelManagementEndpoints(this IEndpointRouteBuilder app)
    {
        var fuelGroup = app.MapGroup("/api/v1/fuel-management").WithTags("Fuel Management & Yard Dispensing");

        fuelGroup.MapGet("/summary", async (
            IFuelManagementService service,
            CancellationToken ct) =>
        {
            var result = await service.GetFuelManagementSummaryAsync();
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetFuelManagementSummary");

        fuelGroup.MapGet("/tanks", async (
            IFuelManagementService service,
            CancellationToken ct) =>
        {
            var result = await service.GetStorageTanksAsync();
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetFuelStorageTanks");

        fuelGroup.MapGet("/tanks/{id:int}", async (
            int id,
            IFuelManagementService service,
            CancellationToken ct) =>
        {
            var result = await service.GetStorageTankByIdAsync(id);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result);
        }).WithName("GetFuelStorageTankById");

        fuelGroup.MapPost("/tanks", async (
            CreateFuelStorageTankRequest request,
            IValidator<CreateFuelStorageTankRequest> validator,
            IFuelManagementService service,
            CancellationToken ct) =>
        {
            var validationResult = await validator.ValidateAsync(request, ct);
            if (!validationResult.IsValid)
            {
                return Results.BadRequest(Result<FuelStorageTankDto>.Failure(
                    string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR"));
            }

            var result = await service.CreateStorageTankAsync(request);
            return result.IsSuccess ? Results.Created($"/api/v1/fuel-management/tanks/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("CreateFuelStorageTank");

        fuelGroup.MapPost("/tanks/{id:int}/telemetry", async (
            int id,
            UpdateTankTelemetryRequest request,
            IValidator<UpdateTankTelemetryRequest> validator,
            IFuelManagementService service,
            CancellationToken ct) =>
        {
            var validationResult = await validator.ValidateAsync(request, ct);
            if (!validationResult.IsValid)
            {
                return Results.BadRequest(Result<FuelStorageTankDto>.Failure(
                    string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR"));
            }

            var result = await service.UpdateTankTelemetryAsync(id, request);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("UpdateTankTelemetry");

        fuelGroup.MapGet("/refills", async (
            IFuelManagementService service,
            CancellationToken ct) =>
        {
            var result = await service.GetTankRefillsAsync();
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetYardTankRefills");

        fuelGroup.MapPost("/refills", async (
            CreateYardTankRefillRequest request,
            IValidator<CreateYardTankRefillRequest> validator,
            IFuelManagementService service,
            CancellationToken ct) =>
        {
            var validationResult = await validator.ValidateAsync(request, ct);
            if (!validationResult.IsValid)
            {
                return Results.BadRequest(Result<YardTankRefillDto>.Failure(
                    string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR"));
            }

            var result = await service.CreateTankRefillAsync(request);
            return result.IsSuccess ? Results.Created($"/api/v1/fuel-management/refills/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("CreateYardTankRefill");

        fuelGroup.MapGet("/dispensers/transactions", async (
            int? unitId,
            IFuelManagementService service,
            CancellationToken ct) =>
        {
            var result = await service.GetDispenserTransactionsAsync(unitId);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetDispenserTransactions");

        fuelGroup.MapPost("/dispensers/dispense", async (
            DispenseFuelTransactionRequest request,
            IValidator<DispenseFuelTransactionRequest> validator,
            IFuelManagementService service,
            CancellationToken ct) =>
        {
            var validationResult = await validator.ValidateAsync(request, ct);
            if (!validationResult.IsValid)
            {
                return Results.BadRequest(Result<FuelDispenserTransactionDto>.Failure(
                    string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR"));
            }

            var result = await service.DispenseFuelTransactionAsync(request);
            return result.IsSuccess ? Results.Created($"/api/v1/fuel-management/dispensers/transactions/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("DispenseFuelTransaction");

        fuelGroup.MapGet("/vouchers", async (
            string? status,
            IFuelManagementService service,
            CancellationToken ct) =>
        {
            var result = await service.GetRouteVouchersAsync(status);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetRouteFuelVouchers");

        fuelGroup.MapPost("/vouchers", async (
            CreateRouteFuelVoucherRequest request,
            IValidator<CreateRouteFuelVoucherRequest> validator,
            IFuelManagementService service,
            CancellationToken ct) =>
        {
            var validationResult = await validator.ValidateAsync(request, ct);
            if (!validationResult.IsValid)
            {
                return Results.BadRequest(Result<RouteFuelVoucherDto>.Failure(
                    string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR"));
            }

            var result = await service.CreateRouteVoucherAsync(request);
            return result.IsSuccess ? Results.Created($"/api/v1/fuel-management/vouchers/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("CreateRouteFuelVoucher");

        fuelGroup.MapPost("/vouchers/{id:int}/confirm", async (
            int id,
            ConfirmRouteFuelVoucherRequest request,
            IValidator<ConfirmRouteFuelVoucherRequest> validator,
            IFuelManagementService service,
            CancellationToken ct) =>
        {
            var validationResult = await validator.ValidateAsync(request, ct);
            if (!validationResult.IsValid)
            {
                return Results.BadRequest(Result<RouteFuelVoucherDto>.Failure(
                    string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR"));
            }

            var result = await service.ConfirmRouteVoucherAsync(id, request);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("ConfirmRouteFuelVoucher");

        fuelGroup.MapGet("/reconciliations", async (
            IFuelManagementService service,
            CancellationToken ct) =>
        {
            var result = await service.GetFuelReconciliationsAsync();
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetFuelReconciliations");

        fuelGroup.MapPost("/reconciliations/run", async (
            RunFuelReconciliationRequest request,
            IValidator<RunFuelReconciliationRequest> validator,
            IFuelManagementService service,
            CancellationToken ct) =>
        {
            var validationResult = await validator.ValidateAsync(request, ct);
            if (!validationResult.IsValid)
            {
                return Results.BadRequest(Result<FuelInvoiceReconciliationDto>.Failure(
                    string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR"));
            }

            var result = await service.ProcessFuelReconciliationAsync(request);
            return result.IsSuccess ? Results.Created($"/api/v1/fuel-management/reconciliations/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("RunFuelReconciliation");

        fuelGroup.MapGet("/tanks/{tankId:int}/current-volume", async (
            int tankId,
            IFuelManagementService service) =>
        {
            var result = await service.GetTankCurrentVolumeLitersAsync(tankId);
            return result.IsSuccess ? Results.Ok(new { liters = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("FuelManagement_GetTankCurrentVolume");

        fuelGroup.MapPost("/autoconsumo", async (
            SaveAutoconsumoLoadRequest request,
            IFuelManagementService service) =>
        {
            var result = await service.SaveAutoconsumoLoadAsync(request);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FuelManagement_SaveAutoconsumo");

        fuelGroup.MapDelete("/autoconsumo/{refillId:int}", async (
            int refillId,
            string? user,
            IFuelManagementService service) =>
        {
            var result = await service.DeleteAutoconsumoLoadAsync(refillId, user ?? "SYSTEM");
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("FuelManagement_DeleteAutoconsumo");

        fuelGroup.MapPost("/autoconsumo/{refillId:int}/send-cxp", async (
            int refillId,
            int? vendorInvoiceId,
            string? invoiceFolio,
            string? user,
            IFuelManagementService service) =>
        {
            var result = await service.SendAutoconsumoToAccountsPayableAsync(refillId, vendorInvoiceId, invoiceFolio, user ?? "SYSTEM");
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FuelManagement_SendAutoconsumoToCxp");

        return app;
    }
}
