using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Common.Results;

namespace Vortex.Api.Endpoints.BorderCrossing;

public static class InternationalDrayageEndpoints
{
    public static IEndpointRouteBuilder MapInternationalDrayageEndpoints(this IEndpointRouteBuilder app)
    {
        var drayageGroup = app.MapGroup("/api/v1/international-drayage").WithTags("International Drayage & Cross-Border Billing");

        drayageGroup.MapGet("/dashboard", async (
            IInternationalDrayageService service,
            CancellationToken ct) =>
        {
            var result = await service.GetDashboardMetricsAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetInternationalDrayageDashboard");

        drayageGroup.MapGet("/trips", async (
            string? filter,
            string? status,
            string? transferType,
            int? page,
            int? pageSize,
            IInternationalDrayageService service,
            CancellationToken ct) =>
        {
            var result = await service.GetTransferTripsAsync(filter, status, transferType, page ?? 1, pageSize ?? 15, ct);
            return Results.Ok(result);
        }).WithName("GetDrayageTransferTrips");

        drayageGroup.MapGet("/trips/{id:int}", async (
            int id,
            IInternationalDrayageService service,
            CancellationToken ct) =>
        {
            var result = await service.GetTransferTripByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result);
        }).WithName("GetDrayageTransferTripById");

        drayageGroup.MapPost("/trips", async (
            CreateDrayageTransferTripDto dto,
            IInternationalDrayageService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateTransferTripAsync(dto, "DESPACHO_TRANSFER", ct);
            return result.IsSuccess ? Results.Created($"/api/v1/international-drayage/trips/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("CreateDrayageTransferTrip");

        drayageGroup.MapPut("/trips/{id:int}/status", async (
            int id,
            UpdateDrayageTransferTripStatusDto dto,
            IInternationalDrayageService service,
            CancellationToken ct) =>
        {
            var result = await service.UpdateTripStatusAsync(id, dto, "MODULO_ADUANAL", ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("UpdateDrayageTransferTripStatus");

        drayageGroup.MapGet("/interchanges", async (
            string? filter,
            string? boxOwner,
            int? page,
            int? pageSize,
            IInternationalDrayageService service,
            CancellationToken ct) =>
        {
            var result = await service.GetInterchangesAsync(filter, boxOwner, page ?? 1, pageSize ?? 15, ct);
            return Results.Ok(result);
        }).WithName("GetInterchangesTir");

        drayageGroup.MapPost("/interchanges", async (
            CreateInterchangeContractTirDto dto,
            IInternationalDrayageService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateInterchangeTirAsync(dto, "INSPECCION_PATIO", ct);
            return result.IsSuccess ? Results.Created($"/api/v1/international-drayage/interchanges/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("CreateInterchangeContractTir");

        drayageGroup.MapGet("/pedimentos", async (
            string? filter,
            string? customsPort,
            int? page,
            int? pageSize,
            IInternationalDrayageService service,
            CancellationToken ct) =>
        {
            var result = await service.GetPedimentosAsync(filter, customsPort, page ?? 1, pageSize ?? 15, ct);
            return Results.Ok(result);
        }).WithName("GetCustomsPedimentos");

        drayageGroup.MapPost("/pedimentos", async (
            CreateCustomsPedimentoRegistrationDto dto,
            IInternationalDrayageService service,
            CancellationToken ct) =>
        {
            var result = await service.CreatePedimentoAsync(dto, "AGENCIA_ADUANAL", ct);
            return result.IsSuccess ? Results.Created($"/api/v1/international-drayage/pedimentos/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("CreateCustomsPedimento");

        drayageGroup.MapGet("/bridge-tolls", async (
            string? filter,
            string? bridgeName,
            int? page,
            int? pageSize,
            IInternationalDrayageService service,
            CancellationToken ct) =>
        {
            var result = await service.GetBridgeTollsAsync(filter, bridgeName, page ?? 1, pageSize ?? 15, ct);
            return Results.Ok(result);
        }).WithName("GetCrossBorderBridgeTolls");

        drayageGroup.MapPost("/bridge-tolls", async (
            CreateCrossBorderBridgeTollRecordDto dto,
            IInternationalDrayageService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateBridgeTollAsync(dto, "CASETA_PUENTE", ct);
            return result.IsSuccess ? Results.Created($"/api/v1/international-drayage/bridge-tolls/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("RegisterCrossBorderBridgeToll");

        drayageGroup.MapGet("/invoices", async (
            string? filter,
            string? paymentStatus,
            int? page,
            int? pageSize,
            IInternationalDrayageService service,
            CancellationToken ct) =>
        {
            var result = await service.GetInvoicesAsync(filter, paymentStatus, page ?? 1, pageSize ?? 15, ct);
            return Results.Ok(result);
        }).WithName("GetInternationalFreightInvoices");

        drayageGroup.MapPost("/invoices", async (
            GenerateInternationalInvoiceDto dto,
            IInternationalDrayageService service,
            CancellationToken ct) =>
        {
            var result = await service.GenerateInternationalFreightInvoiceAsync(dto, "FACTURACION_COMERCIO_EXTERIOR", ct);
            return result.IsSuccess ? Results.Created($"/api/v1/international-drayage/invoices/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("GenerateInternationalFreightInvoice");

        return app;
    }
}
