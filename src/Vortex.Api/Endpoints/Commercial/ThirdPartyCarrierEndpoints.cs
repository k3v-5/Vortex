using System;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Common.Results;

namespace Vortex.Api.Endpoints.Commercial;

public static partial class ThirdPartyCarrierEndpoints
{
    public static IEndpointRouteBuilder MapThirdPartyCarrierEndpoints(this IEndpointRouteBuilder app)
    {
        var carrierGroup = app.MapGroup("/api/v1/third-party-carriers").WithTags("Third-Party Carriers & Subcontracted Freight");

        carrierGroup.MapGet("/dashboard", async (IThirdPartyCarrierService service, CancellationToken ct) =>
        {
            var result = await service.GetDashboardSummaryAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetThirdPartyCarrierDashboardSummary");

        carrierGroup.MapGet("", async (
            int? page,
            int? pageSize,
            string? searchTerm,
            IThirdPartyCarrierService service,
            CancellationToken ct) =>
        {
            var result = await service.GetCarriersAsync(page ?? 1, pageSize ?? 10, searchTerm, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetThirdPartyCarriers");

        carrierGroup.MapGet("/{id:int}", async (int id, IThirdPartyCarrierService service, CancellationToken ct) =>
        {
            var result = await service.GetCarrierByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result);
        }).WithName("GetThirdPartyCarrierById");

        carrierGroup.MapPost("", async (
            CreateThirdPartyCarrierDto dto,
            IValidator<CreateThirdPartyCarrierDto> validator,
            IThirdPartyCarrierService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(dto, ct);
            if (!val.IsValid) return Results.ValidationProblem(val.ToDictionary());

            var result = await service.CreateCarrierAsync(dto, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/third-party-carriers/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("CreateThirdPartyCarrier");

        carrierGroup.MapGet("/{id:int}/bank-accounts", async (int id, IThirdPartyCarrierService service, CancellationToken ct) =>
        {
            var result = await service.GetBankAccountsAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetCarrierBankAccounts");

        carrierGroup.MapPost("/{id:int}/bank-accounts", async (
            int id,
            CreateCarrierBankAccountDto dto,
            IValidator<CreateCarrierBankAccountDto> validator,
            IThirdPartyCarrierService service,
            CancellationToken ct) =>
        {
            var model = dto with { ThirdPartyCarrierId = id };
            var val = await validator.ValidateAsync(model, ct);
            if (!val.IsValid) return Results.ValidationProblem(val.ToDictionary());

            var result = await service.CreateBankAccountAsync(model, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/third-party-carriers/{id}/bank-accounts/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("AddCarrierBankAccount");

        carrierGroup.MapGet("/{id:int}/equipment", async (int id, IThirdPartyCarrierService service, CancellationToken ct) =>
        {
            var result = await service.GetEquipmentListAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetCarrierEquipmentList");

        carrierGroup.MapPost("/{id:int}/equipment", async (
            int id,
            CreateCarrierAssignedEquipmentDto dto,
            IValidator<CreateCarrierAssignedEquipmentDto> validator,
            IThirdPartyCarrierService service,
            CancellationToken ct) =>
        {
            var model = dto with { ThirdPartyCarrierId = id };
            var val = await validator.ValidateAsync(model, ct);
            if (!val.IsValid) return Results.ValidationProblem(val.ToDictionary());

            var result = await service.CreateEquipmentAsync(model, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/third-party-carriers/{id}/equipment/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("AddCarrierEquipment");

        carrierGroup.MapGet("/trips", async (
            int? page,
            int? pageSize,
            string? status,
            IThirdPartyCarrierService service,
            CancellationToken ct) =>
        {
            var result = await service.GetTripAssignmentsAsync(page ?? 1, pageSize ?? 10, status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetSubcontractedTripAssignments");

        carrierGroup.MapPost("/trips", async (
            CreateSubcontractedTripAssignmentDto dto,
            IValidator<CreateSubcontractedTripAssignmentDto> validator,
            IThirdPartyCarrierService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(dto, ct);
            if (!val.IsValid) return Results.ValidationProblem(val.ToDictionary());

            var result = await service.AssignTripAsync(dto, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/third-party-carriers/trips/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("AssignSubcontractedTrip");

        carrierGroup.MapPost("/trips/{id:int}/complete-delivery", async (
            int id,
            DateTime? deliveryDate,
            IThirdPartyCarrierService service,
            CancellationToken ct) =>
        {
            var date = deliveryDate ?? DateTime.UtcNow;
            var result = await service.CompleteDeliveryAsync(id, date, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("CompleteSubcontractedTripDelivery");

        carrierGroup.MapGet("/settlements", async (
            int? page,
            int? pageSize,
            string? status,
            IThirdPartyCarrierService service,
            CancellationToken ct) =>
        {
            var result = await service.GetSettlementsAsync(page ?? 1, pageSize ?? 10, status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetCarrierFreightSettlements");

        carrierGroup.MapPost("/settlements", async (
            CreateCarrierFreightSettlementDto dto,
            IValidator<CreateCarrierFreightSettlementDto> validator,
            IThirdPartyCarrierService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(dto, ct);
            if (!val.IsValid) return Results.ValidationProblem(val.ToDictionary());

            var result = await service.CreateSettlementAsync(dto, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/third-party-carriers/settlements/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("CreateCarrierFreightSettlement");

        carrierGroup.MapPost("/settlements/{id:int}/authorize", async (
            int id,
            AuthorizeCarrierSettlementDto dto,
            IThirdPartyCarrierService service,
            CancellationToken ct) =>
        {
            var result = await service.AuthorizeSettlementAsync(id, dto, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("AuthorizeCarrierFreightSettlement");

        carrierGroup.MapPost("/settlements/{id:int}/disburse", async (
            int id,
            DisburseSettlementDto dto,
            IThirdPartyCarrierService service,
            CancellationToken ct) =>
        {
            var result = await service.DisburseSettlementAsync(id, dto, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("DisburseCarrierFreightSettlement");

        carrierGroup.MapGet("/invoices", async (
            int? page,
            int? pageSize,
            IThirdPartyCarrierService service,
            CancellationToken ct) =>
        {
            var result = await service.GetInvoiceReconciliationsAsync(page ?? 1, pageSize ?? 10, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetCarrierInvoiceReconciliations");

        carrierGroup.MapPost("/invoices/reconcile", async (
            CreateInvoiceReconciliationDto dto,
            IValidator<CreateInvoiceReconciliationDto> validator,
            IThirdPartyCarrierService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(dto, ct);
            if (!val.IsValid) return Results.ValidationProblem(val.ToDictionary());

            var result = await service.ReconcileInvoiceAsync(dto, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/third-party-carriers/invoices/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("ReconcileCarrierInvoice");

        MapFleetOwnersLegacyParity(carrierGroup);
        MapD01189OwnerOrderLinksLegacyParity(carrierGroup);

        return app;
    }
}
