using System.Collections.Generic;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Settlement;

public static partial class TripCashAdvancesEndpoints
{
    public static IEndpointRouteBuilder MapTripCashAdvancesEndpoints(this IEndpointRouteBuilder app)
    {
        var tripAdvancesGroup = app.MapGroup("/api/v1/trip-advances").WithTags("TripAdvances");

        tripAdvancesGroup.MapGet("/pending", async (int? companyId, ITenantContext tenantContext, ITripCashAdvanceService service, CancellationToken ct) =>
        {
            var result = await service.GetPendingDisbursementsAsync(ResolveCompanyId(companyId, tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TripAdvances_GetPendingDisbursements");

        tripAdvancesGroup.MapPost("/request", async (CreateTripCashAdvanceDisbursementRequest request, ITripCashAdvanceService service, CancellationToken ct) =>
        {
            var result = await service.RequestOperatorAdvanceAsync(request, ct);
            return result.IsSuccess 
                ? Results.Created($"/api/v1/trip-advances/{result.Value!.Id}", result.Value) 
                : Results.BadRequest(new { error = result.Error });
        }).WithName("TripAdvances_RequestOperatorAdvance");

        tripAdvancesGroup.MapPost("/authorize", async (AuthorizeCashAdvanceRequest request, ITripCashAdvanceService service, CancellationToken ct) =>
        {
            var result = await service.AuthorizeOperatorAdvanceAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TripAdvances_AuthorizeOperatorAdvance");

        tripAdvancesGroup.MapGet("/voucher/{id:int}", async (int id, ITripCashAdvanceService service, CancellationToken ct) =>
        {
            var result = await service.GenerateCashAdvanceVoucherAsync(id, ct);
            return result.IsSuccess ? Results.Ok(new { voucher = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("TripAdvances_GenerateVoucher");

        tripAdvancesGroup.MapGet("/batches", async (int? companyId, ITenantContext tenantContext, ITripCashAdvanceService service, CancellationToken ct) =>
        {
            var result = await service.GetDisbursementBatchesAsync(ResolveCompanyId(companyId, tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TripAdvances_GetBatches");

        tripAdvancesGroup.MapPost("/batches/generate", async (GenerateTreasuryLayoutBatchRequest request, ITripCashAdvanceService service, CancellationToken ct) =>
        {
            var result = await service.GenerateTreasuryBatchAsync(request, ct);
            return result.IsSuccess 
                ? Results.Created($"/api/v1/trip-advances/batches/{result.Value!.Id}", result.Value) 
                : Results.BadRequest(new { error = result.Error });
        }).WithName("TripAdvances_GenerateBatch");

        tripAdvancesGroup.MapPost("/batches/confirm-bank", async (ApplyBankDisbursementConfirmationRequest request, ITripCashAdvanceService service, CancellationToken ct) =>
        {
            var result = await service.ConfirmBankDisbursementAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TripAdvances_ConfirmBankDisbursement");

        tripAdvancesGroup.MapGet("/vendors", async (int? companyId, ITenantContext tenantContext, string? status, ITripCashAdvanceService service, CancellationToken ct) =>
        {
            var result = await service.GetVendorAdvancesAsync(ResolveCompanyId(companyId, tenantContext), status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TripAdvances_GetVendorAdvances");

        tripAdvancesGroup.MapPost("/vendors/request", async (CreateVendorSubcontractorAdvanceRequest request, ITripCashAdvanceService service, CancellationToken ct) =>
        {
            var result = await service.RequestVendorAdvanceAsync(request, ct);
            return result.IsSuccess 
                ? Results.Created($"/api/v1/trip-advances/vendors/{result.Value!.Id}", result.Value) 
                : Results.BadRequest(new { error = result.Error });
        }).WithName("TripAdvances_RequestVendorAdvance");

        tripAdvancesGroup.MapPost("/vendors/authorize", async (AuthorizeVendorAdvanceRequest request, ITripCashAdvanceService service, CancellationToken ct) =>
        {
            var result = await service.AuthorizeVendorAdvanceAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TripAdvances_AuthorizeVendorAdvance");

        tripAdvancesGroup.MapGet("/vendors/{id:int}", async (int id, int? companyId, ITenantContext tenantContext, ITripCashAdvanceService service, CancellationToken ct) =>
        {
            var result = await service.GetVendorAdvanceByIdAsync(id, ResolveCompanyId(companyId, tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("TripAdvances_GetVendorAdvanceById");

        tripAdvancesGroup.MapDelete("/vendors/{id:int}", async (int id, int? companyId, ITenantContext tenantContext, ITripCashAdvanceService service, CancellationToken ct) =>
        {
            var result = await service.DeleteVendorAdvanceAsync(id, ResolveCompanyId(companyId, tenantContext), ct);
            return result.IsSuccess ? Results.Ok(new { message = "El registro fue eliminado correctamente!." }) : Results.BadRequest(new { error = result.Error });
        }).WithName("TripAdvances_DeleteVendorAdvance");

        tripAdvancesGroup.MapPost("/vendors/{id:int}/send-authorization", async (int id, int? companyId, ITenantContext tenantContext, ITripCashAdvanceService service, CancellationToken ct) =>
        {
            var result = await service.SendVendorAdvanceAuthorizationNotificationAsync(id, ResolveCompanyId(companyId, tenantContext), ct);
            return result.IsSuccess ? Results.Ok(new { message = "El correo fue enviado exitosamente" }) : Results.BadRequest(new { error = result.Error });
        }).WithName("TripAdvances_SendVendorAdvanceAuthorization");

        tripAdvancesGroup.MapGet("/team-settlements", async (int? companyId, ITenantContext tenantContext, ITripCashAdvanceService service, CancellationToken ct) =>
        {
            var result = await service.GetTeamDriverSettlementsAsync(ResolveCompanyId(companyId, tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TripAdvances_GetTeamDriverSettlements");

        tripAdvancesGroup.MapPost("/team-settlements", async (CreateTeamDriverAdvanceSettlementRequest request, ITripCashAdvanceService service, CancellationToken ct) =>
        {
            var result = await service.CreateTeamDriverSettlementAsync(request, ct);
            return result.IsSuccess 
                ? Results.Created($"/api/v1/trip-advances/team-settlements/{result.Value!.Id}", result.Value) 
                : Results.BadRequest(new { error = result.Error });
        }).WithName("TripAdvances_CreateTeamDriverSettlement");

        tripAdvancesGroup.MapPost("/team-settlements/{id:int}/apply", async (int id, string settledBy, ITripCashAdvanceService service, CancellationToken ct) =>
        {
            var result = await service.ApplyTeamDriverSettlementAsync(id, settledBy, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TripAdvances_ApplyTeamDriverSettlement");

        tripAdvancesGroup.MapGet("/fixed-policies", async (int? companyId, ITenantContext tenantContext, ITripCashAdvanceService service, CancellationToken ct) =>
        {
            var result = await service.GetFixedPoliciesAsync(ResolveCompanyId(companyId, tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TripAdvances_GetFixedPolicies");

        tripAdvancesGroup.MapPost("/fixed-policies", async (UpsertRouteFixedCashAdvancePolicyRequest request, ITripCashAdvanceService service, CancellationToken ct) =>
        {
            var result = await service.UpdateFixedPolicyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TripAdvances_UpsertFixedPolicy");

        tripAdvancesGroup.MapGet("/fixed-policies/{id:int}", async (int id, int? companyId, ITenantContext tenantContext, ITripCashAdvanceService service, CancellationToken ct) =>
        {
            var result = await service.GetFixedPolicyByIdAsync(id, ResolveCompanyId(companyId, tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("TripAdvances_GetFixedPolicyById");

        tripAdvancesGroup.MapDelete("/fixed-policies/{id:int}", async (int id, int? companyId, ITenantContext tenantContext, ITripCashAdvanceService service, CancellationToken ct) =>
        {
            var result = await service.DeleteFixedPolicyAsync(id, ResolveCompanyId(companyId, tenantContext), ct);
            return result.IsSuccess ? Results.Ok(new { message = "El registro ha sido eliminado" }) : Results.BadRequest(new { error = result.Error });
        }).WithName("TripAdvances_DeleteFixedPolicy");

        tripAdvancesGroup.MapGet("/kpis", async (int? companyId, ITenantContext tenantContext, ITripCashAdvanceService service, CancellationToken ct) =>
        {
            var result = await service.GetKpisAsync(ResolveCompanyId(companyId, tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TripAdvances_GetKpis");

        tripAdvancesGroup.MapGet("/audit-logs", async (int? companyId, string? entityName, ITenantContext tenantContext, ITripCashAdvanceService service, CancellationToken ct) =>
        {
            var result = await service.GetAuditLogsAsync(ResolveCompanyId(companyId, tenantContext), entityName, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TripAdvances_GetAuditLogs");

        MapD01191TravelAdvancesReportLegacyParity(tripAdvancesGroup);
        MapD01192VendorAdvanceAuthorizationsLegacyParity(tripAdvancesGroup);

        return app;
    }

    private static int ResolveCompanyId(int? companyId, ITenantContext ctx) =>
        companyId.HasValue && companyId.Value > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
