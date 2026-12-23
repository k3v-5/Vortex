using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.CommercialPortal.DTOs;
using Vortex.Application.Features.CommercialPortal.Services;
using Vortex.Domain.Entities;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Commercial;

public static class CommercialPortalEndpoints
{
    public static IEndpointRouteBuilder MapCommercialPortalEndpoints(this IEndpointRouteBuilder app)
    {
        var commercialPortalGroup = app.MapGroup("/api/v1/commercial-portal").WithTags("Commercial Portals, B2B Self-Service & Evidence");

        commercialPortalGroup.MapGet("/kpis", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ICommercialPortalService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetKpisAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CommercialPortal_GetKpis");

        commercialPortalGroup.MapGet("/accounts", async (
            [FromQuery] CommercialAccountType? accountType,
            [FromQuery] string? search,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ICommercialPortalService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetCommercialAccountsAsync(cid, accountType, search, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CommercialPortal_GetAccounts");

        commercialPortalGroup.MapGet("/accounts/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ICommercialPortalService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetCommercialAccountByIdAsync(id, cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("CommercialPortal_GetAccountById");

        commercialPortalGroup.MapPost("/accounts", async (
            [FromBody] CreateCommercialAccountRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ICommercialPortalService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.CreateCommercialAccountAsync(request, cid, "ApiUser", ct);
            return result.IsSuccess ? Results.Created($"/api/v1/commercial-portal/accounts/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CommercialPortal_CreateAccount");

        commercialPortalGroup.MapPut("/accounts/credit", async (
            [FromBody] UpdateCommercialAccountCreditRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ICommercialPortalService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.UpdateCommercialAccountCreditAsync(request, cid, "ApiUser", ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CommercialPortal_UpdateCredit");

        commercialPortalGroup.MapGet("/users", async (
            [FromQuery] int? accountId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ICommercialPortalService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetPortalUsersAsync(accountId, cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CommercialPortal_GetUsers");

        commercialPortalGroup.MapPost("/users", async (
            [FromBody] RegisterPortalUserAccessRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ICommercialPortalService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.CreatePortalUserAccessAsync(request, cid, "ApiUser", ct);
            return result.IsSuccess ? Results.Created($"/api/v1/commercial-portal/users/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CommercialPortal_RegisterUser");

        commercialPortalGroup.MapGet("/evidences", async (
            [FromQuery] int? accountId,
            [FromQuery] string? shippingOrderFolio,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ICommercialPortalService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetDeliveryEvidencesAsync(accountId, shippingOrderFolio, cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CommercialPortal_GetEvidences");

        commercialPortalGroup.MapPost("/evidences", async (
            [FromBody] UploadDeliveryEvidenceRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ICommercialPortalService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.UploadDeliveryEvidenceAsync(request, cid, "ApiUser", ct);
            return result.IsSuccess ? Results.Created($"/api/v1/commercial-portal/evidences/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CommercialPortal_UploadEvidence");

        commercialPortalGroup.MapGet("/incidents", async (
            [FromQuery] int? accountId,
            [FromQuery] CommercialIncidentStatus? status,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ICommercialPortalService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetCommercialIncidentsAsync(accountId, status, cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CommercialPortal_GetIncidents");

        commercialPortalGroup.MapPost("/incidents", async (
            [FromBody] ReportCommercialIncidentRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ICommercialPortalService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.ReportCommercialIncidentAsync(request, cid, "ApiUser", ct);
            return result.IsSuccess ? Results.Created($"/api/v1/commercial-portal/incidents/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CommercialPortal_ReportIncident");

        commercialPortalGroup.MapPut("/incidents/resolve", async (
            [FromBody] ResolveCommercialIncidentRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ICommercialPortalService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.ResolveCommercialIncidentAsync(request, cid, "ApiUser", ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CommercialPortal_ResolveIncident");

        commercialPortalGroup.MapGet("/accounts/{accountId:int}/billing-requirements", async (
            int accountId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ICommercialPortalService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetClientBillingRequirementAsync(accountId, cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CommercialPortal_GetBillingRequirements");

        commercialPortalGroup.MapPost("/accounts/billing-requirements", async (
            [FromBody] SetClientBillingRequirementRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ICommercialPortalService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.SetClientBillingRequirementAsync(request, cid, "ApiUser", ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CommercialPortal_SetBillingRequirements");

        commercialPortalGroup.MapGet("/accounts/{accountId:int}/statements", async (
            int accountId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ICommercialPortalService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetStatementItemsAsync(accountId, cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CommercialPortal_GetStatements");

        commercialPortalGroup.MapGet("/lookups/{category}", async (
            string category,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ICommercialPortalService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetLookupsAsync(category, cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CommercialPortal_GetLookups");

        return app;
    }

    private static int ResolveCompanyId(int? companyId, int? companyIdHeader, ITenantContext ctx) =>
        companyId ?? companyIdHeader ?? (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
