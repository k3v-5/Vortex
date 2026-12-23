using Vortex.Application.Tenancy;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.TripSettlements.DTOs;
using Vortex.Application.Features.TripSettlements.Services;

namespace Vortex.Api.Endpoints.Settlement;

public static partial class TripSettlementsEndpoints
{
    public static IEndpointRouteBuilder MapTripSettlementsEndpoints(this IEndpointRouteBuilder app)
    {
        var settlementsGroup = app.MapGroup("/api/v1/settlements")
            .WithTags("TripSettlements");

        settlementsGroup.MapGet("/", async (
            int? companyId, ITenantContext tenantContext,
            string? status,
            ITripSettlementService service,
            CancellationToken ct) =>
        {
            var result = await service.GetSettlementsAsync(ResolveCompanyId(companyId, tenantContext), status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Settlements_GetList");

        settlementsGroup.MapGet("/{id:int}", async (
            int id,
            int? companyId, ITenantContext tenantContext,
            ITripSettlementService service,
            CancellationToken ct) =>
        {
            var result = await service.GetSettlementByIdAsync(id, ResolveCompanyId(companyId, tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("Settlements_GetById");

        settlementsGroup.MapPost("/", async (
            CreatePartnerTripSettlementRequest request,
            ITripSettlementService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateSettlementAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/settlements/{result.Value!.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("Settlements_Create");

        settlementsGroup.MapPost("/authorize", async (
            AuthorizePartnerTripSettlementRequest request,
            ITripSettlementService service,
            CancellationToken ct) =>
        {
            var result = await service.AuthorizeSettlementAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Settlements_Authorize");

        settlementsGroup.MapPost("/{id:int}/cancel", async (
            int id,
            [FromBody] string reason,
            int? companyId, ITenantContext tenantContext,
            ITripSettlementService service,
            CancellationToken ct) =>
        {
            var result = await service.CancelSettlementAsync(id, reason ?? "Cancelada por usuario", ResolveCompanyId(companyId, tenantContext), ct);
            return result.IsSuccess ? Results.Ok(new { message = "Liquidación cancelada exitosamente." }) : Results.BadRequest(result.Error);
        }).WithName("Settlements_Cancel");

        settlementsGroup.MapGet("/lasher-receipts", async (
            int? companyId, ITenantContext tenantContext,
            string? status,
            ITripSettlementService service,
            CancellationToken ct) =>
        {
            var result = await service.GetLasherReceiptsAsync(ResolveCompanyId(companyId, tenantContext), status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Settlements_GetLasherReceipts");

        settlementsGroup.MapPost("/lasher-receipts", async (
            CreateCargoLasherReceiptRequest request,
            ITripSettlementService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateLasherReceiptAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/settlements/lasher-receipts/{result.Value!.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("Settlements_CreateLasherReceipt");

        settlementsGroup.MapPost("/lasher-receipts/group", async (
            GroupCargoLasherReceiptsRequest request,
            ITripSettlementService service,
            CancellationToken ct) =>
        {
            var result = await service.GroupLasherReceiptsAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Settlements_GroupLasherReceipts");

        settlementsGroup.MapGet("/treasury-layouts", async (
            int? companyId, ITenantContext tenantContext,
            ITripSettlementService service,
            CancellationToken ct) =>
        {
            var result = await service.GetTreasuryLayoutsAsync(ResolveCompanyId(companyId, tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Settlements_GetTreasuryLayouts");

        settlementsGroup.MapPost("/treasury-layouts/generate", async (
            GenerateTreasuryLayoutRequest request,
            ITripSettlementService service,
            CancellationToken ct) =>
        {
            var result = await service.GenerateTreasuryLayoutAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Settlements_GenerateTreasuryLayout");

        settlementsGroup.MapGet("/lasher-concepts", async (
            int? companyId, ITenantContext tenantContext,
            ITripSettlementService service,
            CancellationToken ct) =>
        {
            var result = await service.GetLasherConceptsAsync(ResolveCompanyId(companyId, tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Settlements_GetLasherConcepts");

        settlementsGroup.MapGet("/lasher-concepts/{id:int}", async (
            int id,
            int? companyId, ITenantContext tenantContext,
            ITripSettlementService service,
            CancellationToken ct) =>
        {
            var result = await service.GetLasherConceptByIdAsync(id, ResolveCompanyId(companyId, tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("Settlements_GetLasherConceptById");

        settlementsGroup.MapPost("/lasher-concepts", async (
            UpsertCargoLasherConceptRequest request,
            ITripSettlementService service,
            CancellationToken ct) =>
        {
            var result = await service.UpsertLasherConceptAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Settlements_UpsertLasherConcept");

        settlementsGroup.MapDelete("/lasher-concepts/{id:int}", async (
            int id,
            int? companyId, ITenantContext tenantContext,
            ITripSettlementService service,
            CancellationToken ct) =>
        {
            var result = await service.DeleteLasherConceptAsync(id, ResolveCompanyId(companyId, tenantContext), ct);
            return result.IsSuccess ? Results.Ok(new { message = $"El registro {id} fue eliminado!!! " }) : Results.BadRequest(result.Error);
        }).WithName("Settlements_DeleteLasherConcept");

        MapLasherConceptsLegacyParityEndpoints(settlementsGroup);

        return app;
    }

    private static int ResolveCompanyId(int? companyId, ITenantContext ctx) =>
        companyId.HasValue && companyId.Value > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
