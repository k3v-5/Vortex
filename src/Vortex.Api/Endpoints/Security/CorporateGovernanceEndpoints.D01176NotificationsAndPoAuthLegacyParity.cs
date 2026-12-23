using System;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Governance.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Security;

public static partial class CorporateGovernanceEndpoints
{
    private static void MapD01176NotificationsAndPoAuthLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/pending-notifications", async (
            [FromQuery] int? companyId,
            [FromQuery] string? userLogin,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.QueryPendingTaskNotificationsLegacyAsync(cid, userLogin, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Governance_D01176_QueryPendingNotifications");

        group.MapPost("/pending-notifications", async (
            [FromBody] SavePendingTaskNotificationLegacyRequest request,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(request.CompanyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.SavePendingTaskNotificationLegacyAsync(request with { CompanyId = cid }, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Governance_D01176_SavePendingNotification");

        group.MapGet("/po-staggered-approvals", async (
            [FromQuery] int? companyId,
            [FromQuery] string? productCode,
            [FromQuery] string? productName,
            [FromQuery] string? orderFolio,
            [FromQuery] string? supplierName,
            [FromQuery] string? requesterName,
            [FromQuery] string? baseCode,
            [FromQuery] string? generatedByUser,
            [FromQuery] string? status,
            [FromQuery] string? userFilter,
            [FromQuery] string? assignedAuthorizerUser,
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.QueryPurchaseOrderStaggeredApprovalsLegacyAsync(
                cid, productCode, productName, orderFolio, supplierName, requesterName, baseCode,
                generatedByUser, status, userFilter, assignedAuthorizerUser, startDateUtc, endDateUtc, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Governance_D01176_QueryPoStaggeredApprovals");

        group.MapPost("/po-staggered-approvals", async (
            [FromBody] SavePurchaseOrderStaggeredApprovalLegacyRequest request,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(request.CompanyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.SavePurchaseOrderStaggeredApprovalLegacyAsync(request with { CompanyId = cid }, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Governance_D01176_SavePoStaggeredApproval");

        group.MapPost("/po-staggered-approvals/batch-authorize", async (
            [FromBody] BatchAuthorizePurchaseOrderFoliosLegacyRequest request,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(request.CompanyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.BatchAuthorizePurchaseOrderFoliosLegacyAsync(request with { CompanyId = cid }, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Governance_D01176_BatchAuthorizePoFolios");

        group.MapPost("/po-staggered-approvals/{recordId:int}/deauthorize", async (
            int recordId,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.DeauthorizeStaggeredPurchaseOrderLegacyAsync(cid, recordId, user, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Governance_D01176_DeauthorizePoStaggered");

        group.MapPost("/po-staggered-approvals/{recordId:int}/cancel", async (
            int recordId,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.CancelStaggeredPurchaseOrderLineLegacyAsync(cid, recordId, user, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Governance_D01176_CancelPoStaggeredLine");

        group.MapGet("/po-partidas-auth2", async (
            [FromQuery] int? companyId,
            [FromQuery] string? orderFolio,
            [FromQuery] string? supplierName,
            [FromQuery] string? requesterName,
            [FromQuery] string? status,
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] string? userLogin,
            [FromQuery] decimal? userMaxPurchaseLimit,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.QueryPurchaseOrderPartidasForAuth2LegacyAsync(
                cid, orderFolio, supplierName, requesterName, status, startDateUtc, endDateUtc, userLogin, userMaxPurchaseLimit, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Governance_D01176_QueryPoPartidasAuth2");

        group.MapPost("/po-partidas-auth2", async (
            [FromBody] SavePurchaseOrderPartidaMonitorLegacyRequest request,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(request.CompanyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.SavePurchaseOrderPartidaMonitorLegacyAsync(request with { CompanyId = cid }, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Governance_D01176_SavePoPartida");

        group.MapDelete("/po-partidas-auth2/{recordId:int}", async (
            int recordId,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.DeletePurchaseOrderPartidaSafelyLegacyAsync(cid, recordId, user, ct);
            return res.IsSuccess ? Results.Ok(new { deleted = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Governance_D01176_DeletePoPartida");

        group.MapPost("/po-partidas-auth2/batch-communicate", async (
            [FromBody] BatchPurchaseOrderCommunicationLegacyRequest request,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(request.CompanyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.ProcessBatchPurchaseOrderPrintOrEmailLegacyAsync(request with { CompanyId = cid }, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Governance_D01176_BatchCommunicatePo");

        group.MapGet("/po-user-approvals", async (
            [FromQuery] int? companyId,
            [FromQuery] string? productCode,
            [FromQuery] string? productName,
            [FromQuery] string? orderFolio,
            [FromQuery] string? supplierName,
            [FromQuery] string? requesterName,
            [FromQuery] string? status,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.QueryUserPurchaseOrderDetailsLegacyAsync(
                cid, productCode, productName, orderFolio, supplierName, requesterName, status, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Governance_D01176_QueryUserPoDetails");

        group.MapPost("/po-user-approvals/{recordId:int}/authorize", async (
            int recordId,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.AuthorizeUserPurchaseOrderLineLegacyAsync(cid, recordId, user, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Governance_D01176_AuthorizeUserPoLine");

        group.MapPost("/po-user-approvals/{recordId:int}/cancel", async (
            int recordId,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.CancelUserPurchaseOrderLineLegacyAsync(cid, recordId, user, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Governance_D01176_CancelUserPoLine");
    }
}
