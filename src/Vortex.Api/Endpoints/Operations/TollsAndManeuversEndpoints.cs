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

public static class TollsAndManeuversEndpoints
{
    public static IEndpointRouteBuilder MapTollsAndManeuversEndpoints(this IEndpointRouteBuilder app)
    {
        var tollsGroup = app.MapGroup("/api/v1/tolls-and-maneuvers").WithTags("TollsAndManeuvers");

        tollsGroup.MapGet("/summary", async (
            ITollAndManeuverService service) =>
        {
            var result = await service.GetTollAndManeuverSummaryAsync();
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetTollsSummary");

        tollsGroup.MapGet("/booths", async (
            ITollAndManeuverService service) =>
        {
            var result = await service.GetTollBoothsAsync();
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetTollBooths");

        tollsGroup.MapGet("/booths/{id:int}", async (
            int id,
            ITollAndManeuverService service) =>
        {
            var result = await service.GetTollBoothByIdAsync(id);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result);
        }).WithName("GetTollBoothById");

        tollsGroup.MapPost("/booths", async (
            CreateTollBoothRequest request,
            IValidator<CreateTollBoothRequest> validator,
            ITollAndManeuverService service,
            CancellationToken ct) =>
        {
            var validationResult = await validator.ValidateAsync(request, ct);
            if (!validationResult.IsValid)
            {
                return Results.BadRequest(Result<TollBoothDto>.Failure(
                    string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR"));
            }

            var result = await service.CreateTollBoothAsync(request);
            return result.IsSuccess ? Results.Created($"/api/v1/tolls-and-maneuvers/booths/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("CreateTollBooth");

        tollsGroup.MapGet("/tags", async (
            int? unitId,
            ITollAndManeuverService service) =>
        {
            var result = await service.GetVehicleTollTagsAsync(unitId);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetVehicleTollTags");

        tollsGroup.MapPost("/tags", async (
            RegisterVehicleTollTagRequest request,
            IValidator<RegisterVehicleTollTagRequest> validator,
            ITollAndManeuverService service,
            CancellationToken ct) =>
        {
            var validationResult = await validator.ValidateAsync(request, ct);
            if (!validationResult.IsValid)
            {
                return Results.BadRequest(Result<VehicleTollTagDto>.Failure(
                    string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR"));
            }

            var result = await service.CreateVehicleTollTagAsync(request);
            return result.IsSuccess ? Results.Created($"/api/v1/tolls-and-maneuvers/tags/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("RegisterVehicleTollTag");

        tollsGroup.MapGet("/crossings", async (
            int? unitId,
            string? auditStatus,
            ITollAndManeuverService service) =>
        {
            var result = await service.GetTollCrossingTransactionsAsync(unitId, auditStatus);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetTollCrossings");

        tollsGroup.MapPost("/crossings", async (
            RecordTollCrossingRequest request,
            IValidator<RecordTollCrossingRequest> validator,
            ITollAndManeuverService service,
            CancellationToken ct) =>
        {
            var validationResult = await validator.ValidateAsync(request, ct);
            if (!validationResult.IsValid)
            {
                return Results.BadRequest(Result<TollCrossingTransactionDto>.Failure(
                    string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR"));
            }

            var result = await service.CreateTollCrossingAsync(request);
            return result.IsSuccess ? Results.Created($"/api/v1/tolls-and-maneuvers/crossings/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("RecordTollCrossing");

        tollsGroup.MapGet("/maneuvers", async (
            string? status,
            ITollAndManeuverService service) =>
        {
            var result = await service.GetManeuverVouchersAsync(status);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetManeuverVouchers");

        tollsGroup.MapPost("/maneuvers", async (
            CreateManeuverVoucherRequest request,
            IValidator<CreateManeuverVoucherRequest> validator,
            ITollAndManeuverService service,
            CancellationToken ct) =>
        {
            var validationResult = await validator.ValidateAsync(request, ct);
            if (!validationResult.IsValid)
            {
                return Results.BadRequest(Result<LoadingUnloadingManeuverVoucherDto>.Failure(
                    string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR"));
            }

            var result = await service.CreateManeuverVoucherAsync(request);
            return result.IsSuccess ? Results.Created($"/api/v1/tolls-and-maneuvers/maneuvers/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("CreateManeuverVoucher");

        tollsGroup.MapPost("/maneuvers/{id:int}/authorize", async (
            int id,
            ITollAndManeuverService service) =>
        {
            var result = await service.AuthorizeManeuverVoucherAsync(id);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("AuthorizeManeuverVoucher");

        tollsGroup.MapGet("/reconciliations", async (
            ITollAndManeuverService service) =>
        {
            var result = await service.GetTollReconciliationsAsync();
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetTollReconciliations");

        tollsGroup.MapPost("/reconciliations/run", async (
            RunTollInvoiceReconciliationRequest request,
            IValidator<RunTollInvoiceReconciliationRequest> validator,
            ITollAndManeuverService service,
            CancellationToken ct) =>
        {
            var validationResult = await validator.ValidateAsync(request, ct);
            if (!validationResult.IsValid)
            {
                return Results.BadRequest(Result<TollInvoiceReconciliationDto>.Failure(
                    string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR"));
            }

            var result = await service.ProcessTollInvoiceReconciliationAsync(request);
            return result.IsSuccess ? Results.Created($"/api/v1/tolls-and-maneuvers/reconciliations/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("RunTollInvoiceReconciliation");

        return app;
    }
}
