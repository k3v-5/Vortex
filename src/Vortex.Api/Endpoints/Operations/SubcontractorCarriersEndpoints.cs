using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.SubcontractorCarriers;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static partial class SubcontractorCarriersEndpoints
{
    public static IEndpointRouteBuilder MapSubcontractorCarriersEndpoints(this IEndpointRouteBuilder app)
    {
        var subcontractorCarriersGroup = app.MapGroup("/api/v1/subcontractor-carriers")
            .WithTags("SubcontractorCarriers");

        subcontractorCarriersGroup.MapGet("/carriers", async (int? companyId, ITenantContext tenantContext, ISubcontractorCarrierService service, CancellationToken ct) =>
        {
            var cid = companyId ?? 0;
            var result = await service.GetCarriersAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("SubcontractorCarriers_GetCarriers");

        subcontractorCarriersGroup.MapGet("/carriers/{id:int}", async (int id, ITenantContext tenantContext, ISubcontractorCarrierService service, CancellationToken ct) =>
        {
            var result = await service.GetCarrierByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("SubcontractorCarriers_GetCarrierById");

        subcontractorCarriersGroup.MapPost("/carriers", async (CreateSubcontractorCarrierRequest request, ITenantContext tenantContext, ISubcontractorCarrierService service, CancellationToken ct) =>
        {
            var result = await service.CreateCarrierAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/subcontractor-carriers/carriers/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("SubcontractorCarriers_CreateCarrier");

        subcontractorCarriersGroup.MapPut("/carriers/{id:int}", async (int id, UpdateSubcontractorCarrierRequest request, ITenantContext tenantContext, ISubcontractorCarrierService service, CancellationToken ct) =>
        {
            if (id != request.Id)
                return Results.BadRequest("El ID de la ruta no coincide con el cuerpo de la solicitud.");
            var result = await service.UpdateCarrierAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("SubcontractorCarriers_UpdateCarrier");

        subcontractorCarriersGroup.MapGet("/carriers/{id:int}/bank-accounts", async (int id, ITenantContext tenantContext, ISubcontractorCarrierService service, CancellationToken ct) =>
        {
            var result = await service.GetBankAccountsAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("SubcontractorCarriers_GetBankAccounts");

        subcontractorCarriersGroup.MapPost("/carriers/bank-accounts", async (CreateSubcontractorBankAccountRequest request, ITenantContext tenantContext, ISubcontractorCarrierService service, CancellationToken ct) =>
        {
            var result = await service.CreateBankAccountAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/subcontractor-carriers/carriers/{request.SubcontractorCarrierId}/bank-accounts", result.Value) : Results.BadRequest(result.Error);
        }).WithName("SubcontractorCarriers_AddBankAccount");

        subcontractorCarriersGroup.MapPost("/carriers/assign-vehicle", async (AssignSubcontractorVehicleRequest request, ITenantContext tenantContext, ISubcontractorCarrierService service, CancellationToken ct) =>
        {
            var result = await service.AssignVehicleAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("SubcontractorCarriers_AssignVehicle");

        subcontractorCarriersGroup.MapGet("/agreements", async (int? companyId, ITenantContext tenantContext, ISubcontractorCarrierService service, CancellationToken ct) =>
        {
            var cid = companyId ?? 0;
            var result = await service.GetTripAgreementsAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("SubcontractorCarriers_GetTripAgreements");

        subcontractorCarriersGroup.MapGet("/agreements/{id:int}", async (int id, ITenantContext tenantContext, ISubcontractorCarrierService service, CancellationToken ct) =>
        {
            var result = await service.GetTripAgreementByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("SubcontractorCarriers_GetTripAgreementById");

        subcontractorCarriersGroup.MapPost("/agreements", async (CreateSubcontractorTripAgreementRequest request, ITenantContext tenantContext, ISubcontractorCarrierService service, CancellationToken ct) =>
        {
            var result = await service.CreateTripAgreementAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/subcontractor-carriers/agreements/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("SubcontractorCarriers_CreateTripAgreement");

        subcontractorCarriersGroup.MapGet("/agreements/{id:int}/advances", async (int id, ITenantContext tenantContext, ISubcontractorCarrierService service, CancellationToken ct) =>
        {
            var result = await service.GetAdvancesByAgreementAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("SubcontractorCarriers_GetAdvancesByAgreement");

        subcontractorCarriersGroup.MapPost("/advances", async (RequestSubcontractorAdvanceRequest request, ITenantContext tenantContext, ISubcontractorCarrierService service, CancellationToken ct) =>
        {
            var result = await service.RequestAdvanceAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/subcontractor-carriers/advances/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("SubcontractorCarriers_RequestAdvance");

        subcontractorCarriersGroup.MapPost("/advances/{id:int}/authorize", async (int id, string? authorizedByUser, ITenantContext tenantContext, ISubcontractorCarrierService service, CancellationToken ct) =>
        {
            var result = await service.AuthorizeAdvanceAsync(id, authorizedByUser ?? "SYSTEM", ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("SubcontractorCarriers_AuthorizeAdvance");

        subcontractorCarriersGroup.MapPost("/agreements/reconcile-invoice", async (ReconcileTripInvoiceRequest request, ITenantContext tenantContext, ISubcontractorCarrierService service, CancellationToken ct) =>
        {
            var result = await service.ReconcileTripInvoiceAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("SubcontractorCarriers_ReconcileTripInvoice");

        subcontractorCarriersGroup.MapGet("/tracking", async (int? carrierId, int? orderId, ITenantContext tenantContext, ISubcontractorCarrierService service, CancellationToken ct) =>
        {
            var cid = carrierId ?? 0;
            var oid = orderId ?? 0;
            var result = await service.GetTrackingHistoryAsync(cid, oid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("SubcontractorCarriers_GetTracking");

        subcontractorCarriersGroup.MapPost("/tracking", async (CreateLogisticsTrackingRequest request, ITenantContext tenantContext, ISubcontractorCarrierService service, CancellationToken ct) =>
        {
            var result = await service.CreateTrackingEventAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/subcontractor-carriers/tracking/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("SubcontractorCarriers_AddTracking");

        subcontractorCarriersGroup.MapGet("/kpis", async (int? companyId, ITenantContext tenantContext, ISubcontractorCarrierService service, CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetDashboardKpisAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("SubcontractorCarriers_GetKpis");

        MapOwnerBankAccountsParity(subcontractorCarriersGroup);
        MapWave02CarrierOrdersLegacyParity(subcontractorCarriersGroup);

        return app;
    }

    private static int ResolveCompanyId(int? companyId, ITenantContext ctx) =>
        companyId.HasValue && companyId.Value > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
