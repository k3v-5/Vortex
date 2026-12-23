using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.YardOperationsYms.Dtos;
using Vortex.Application.Features.YardOperationsYms.Services;

namespace Vortex.Api.Endpoints.Operations;

public static partial class YardManagementYmsEndpoints
{
    public static IEndpointRouteBuilder MapYardManagementYmsEndpoints(this IEndpointRouteBuilder app)
    {
        var ymsGroup = app.MapGroup("/api/v1/yard-management")
            .WithTags("YardManagementYms")
            .RequireRateLimiting("fixed");

        ymsGroup.MapGet("/dashboard-kpis", async (
            int? terminalId,
            IYardOperationsYmsService service,
            CancellationToken ct) =>
        {
            var result = await service.GetDashboardKpisAsync(terminalId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("YardYms_GetDashboardKpis");

        ymsGroup.MapGet("/terminals", async (
            IYardOperationsYmsService service,
            CancellationToken ct) =>
        {
            var result = await service.GetTerminalsAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("YardYms_GetTerminals");

        ymsGroup.MapGet("/terminals/{id:int}", async (
            int id,
            IYardOperationsYmsService service,
            CancellationToken ct) =>
        {
            var result = await service.GetTerminalByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("YardYms_GetTerminalById");

        ymsGroup.MapPost("/terminals", async (
            CreateYardTerminalRequest request,
            IValidator<CreateYardTerminalRequest> validator,
            IYardOperationsYmsService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid) return Results.BadRequest(val.Errors);
            var result = await service.CreateTerminalAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/yard-management/terminals/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("YardYms_CreateTerminal");

        ymsGroup.MapGet("/terminals/{terminalId:int}/blocks", async (
            int terminalId,
            IYardOperationsYmsService service,
            CancellationToken ct) =>
        {
            var result = await service.GetZoneBlocksAsync(terminalId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("YardYms_GetZoneBlocks");

        ymsGroup.MapPost("/terminals/{terminalId:int}/blocks", async (
            int terminalId,
            CreateYardZoneBlockRequest request,
            IValidator<CreateYardZoneBlockRequest> validator,
            IYardOperationsYmsService service,
            CancellationToken ct) =>
        {
            var effectiveReq = request with { TerminalId = terminalId };
            var val = await validator.ValidateAsync(effectiveReq, ct);
            if (!val.IsValid) return Results.BadRequest(val.Errors);
            var result = await service.CreateZoneBlockAsync(effectiveReq, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/yard-management/terminals/{terminalId}/blocks/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("YardYms_CreateZoneBlock");

        ymsGroup.MapGet("/terminals/{terminalId:int}/slots", async (
            int terminalId,
            int? zoneBlockId,
            string? occupancyStatus,
            IYardOperationsYmsService service,
            CancellationToken ct) =>
        {
            var result = await service.GetParkingBaySlotsAsync(terminalId, zoneBlockId, occupancyStatus, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("YardYms_GetParkingBaySlots");

        ymsGroup.MapPost("/slots/assign", async (
            AssignBaySlotRequest request,
            IValidator<AssignBaySlotRequest> validator,
            IYardOperationsYmsService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid) return Results.BadRequest(val.Errors);
            var result = await service.AssignBaySlotAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("YardYms_AssignBaySlot");

        ymsGroup.MapPost("/slots/{slotId:int}/release", async (
            int slotId,
            IYardOperationsYmsService service,
            CancellationToken ct) =>
        {
            var result = await service.ReleaseBaySlotAsync(slotId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("YardYms_ReleaseBaySlot");

        ymsGroup.MapGet("/stays", async (
            int? terminalId,
            string? status,
            string? search,
            IYardOperationsYmsService service,
            CancellationToken ct) =>
        {
            var result = await service.GetVehicleStaysAsync(terminalId, status, search, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("YardYms_GetVehicleStays");

        ymsGroup.MapGet("/stays/{id:int}", async (
            int id,
            IYardOperationsYmsService service,
            CancellationToken ct) =>
        {
            var result = await service.GetVehicleStayByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("YardYms_GetVehicleStayById");

        ymsGroup.MapPost("/stays/entry", async (
            RegisterVehicleEntryRequest request,
            IValidator<RegisterVehicleEntryRequest> validator,
            IYardOperationsYmsService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid) return Results.BadRequest(val.Errors);
            var result = await service.CreateVehicleEntryAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/yard-management/stays/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("YardYms_RegisterVehicleEntry");

        ymsGroup.MapPost("/stays/exit", async (
            RegisterVehicleExitRequest request,
            IValidator<RegisterVehicleExitRequest> validator,
            IYardOperationsYmsService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid) return Results.BadRequest(val.Errors);
            var result = await service.CreateVehicleExitAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("YardYms_RegisterVehicleExit");

        ymsGroup.MapGet("/moves", async (
            int? terminalId,
            string? status,
            IYardOperationsYmsService service,
            CancellationToken ct) =>
        {
            var result = await service.GetInternalMoveOrdersAsync(terminalId, status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("YardYms_GetInternalMoveOrders");

        ymsGroup.MapPost("/moves", async (
            CreateInternalMoveOrderRequest request,
            IValidator<CreateInternalMoveOrderRequest> validator,
            IYardOperationsYmsService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid) return Results.BadRequest(val.Errors);
            var result = await service.CreateInternalMoveOrderAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/yard-management/moves/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("YardYms_CreateInternalMoveOrder");

        ymsGroup.MapPost("/moves/complete", async (
            CompleteInternalMoveOrderRequest request,
            IValidator<CompleteInternalMoveOrderRequest> validator,
            IYardOperationsYmsService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid) return Results.BadRequest(val.Errors);
            var result = await service.CompleteInternalMoveOrderAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("YardYms_CompleteInternalMoveOrder");

        ymsGroup.MapGet("/vouchers", async (
            int? terminalId,
            string? status,
            IYardOperationsYmsService service,
            CancellationToken ct) =>
        {
            var result = await service.GetManeuverVouchersAsync(terminalId, status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("YardYms_GetManeuverVouchers");

        ymsGroup.MapPost("/vouchers", async (
            CreateYardManeuverVoucherRequest request,
            IValidator<CreateYardManeuverVoucherRequest> validator,
            IYardOperationsYmsService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid) return Results.BadRequest(val.Errors);
            var result = await service.CreateManeuverVoucherAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/yard-management/vouchers/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("YardYms_CreateManeuverVoucher");

        ymsGroup.MapGet("/services-catalog", async (
            IYardOperationsYmsService service,
            CancellationToken ct) =>
        {
            var result = await service.GetYardServiceCatalogsAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("YardYms_GetYardServiceCatalogs");

        ymsGroup.MapPost("/services-catalog", async (
            CreateYardServiceCatalogRequest request,
            IValidator<CreateYardServiceCatalogRequest> validator,
            IYardOperationsYmsService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid) return Results.BadRequest(val.Errors);
            var result = await service.CreateYardServiceCatalogAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/yard-management/services-catalog/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("YardYms_CreateYardServiceCatalog");

        ymsGroup.MapGet("/service-executions", async (
            int? terminalId,
            IYardOperationsYmsService service,
            CancellationToken ct) =>
        {
            var result = await service.GetYardServiceExecutionsAsync(terminalId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("YardYms_GetYardServiceExecutions");

        ymsGroup.MapPost("/service-executions", async (
            ExecuteYardServiceRequest request,
            IValidator<ExecuteYardServiceRequest> validator,
            IYardOperationsYmsService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid) return Results.BadRequest(val.Errors);
            var result = await service.ProcessYardServiceAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/yard-management/service-executions/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("YardYms_ExecuteYardService");

        ymsGroup.MapGet("/stays/{stayRecordId:int}/checks", async (
            int stayRecordId,
            IYardOperationsYmsService service,
            CancellationToken ct) =>
        {
            var result = await service.GetInventoryChecksAsync(stayRecordId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("YardYms_GetInventoryChecks");

        ymsGroup.MapPost("/checks", async (
            CreateInventoryCheckRecordRequest request,
            IValidator<CreateInventoryCheckRecordRequest> validator,
            IYardOperationsYmsService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid) return Results.BadRequest(val.Errors);
            var result = await service.CreateInventoryCheckRecordAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/yard-management/checks/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("YardYms_CreateInventoryCheckRecord");

        ymsGroup.MapGet("/reconciliations", async (
            IYardOperationsYmsService service,
            CancellationToken ct) =>
        {
            var result = await service.GetManeuverInvoiceReconciliationsAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("YardYms_GetManeuverInvoiceReconciliations");

        ymsGroup.MapPost("/reconciliations", async (
            ReconcileManeuverInvoiceRequest request,
            IValidator<ReconcileManeuverInvoiceRequest> validator,
            IYardOperationsYmsService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid) return Results.BadRequest(val.Errors);
            var result = await service.ReconcileManeuverInvoiceAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/yard-management/reconciliations/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("YardYms_ReconcileManeuverInvoice");

        ymsGroup.MapPost("/services-catalog/legacy", async (
            SaveLegacyParkingServiceRequest request,
            IYardOperationsYmsService service,
            CancellationToken ct) =>
        {
            var result = await service.SaveLegacyParkingServiceAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("YardYms_SaveLegacyParkingService");

        ymsGroup.MapDelete("/services-catalog/{id:int}", async (
            int id,
            string? user,
            IYardOperationsYmsService service,
            CancellationToken ct) =>
        {
            var result = await service.DeleteLegacyParkingServiceAsync(id, user, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("YardYms_DeleteLegacyParkingService");

        MapPatioConfigParity(ymsGroup);
        MapVehicleMovementsParity(ymsGroup);
        MapYardDeparturesLegacyParity(ymsGroup);

        return app;
    }
}
