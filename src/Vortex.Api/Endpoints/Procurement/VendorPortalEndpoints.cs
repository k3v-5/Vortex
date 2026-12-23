using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Procurement;

public static partial class VendorPortalEndpoints
{
    public static IEndpointRouteBuilder MapVendorPortalEndpoints(this IEndpointRouteBuilder app)
    {
        var vendorPortalGroup = app.MapGroup("/api/v1/vendor-portal")
            .WithTags("Vendor Portal");

        vendorPortalGroup.MapPost("/accounts", async (
            CreateVendorPortalAccountRequest request,
            ITenantContext tenantContext, IVendorPortalService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateAccountAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/vendor-portal/accounts/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("CreateVendorPortalAccount");

        vendorPortalGroup.MapPost("/compliance/upload", async (
            UploadComplianceDocumentRequest request,
            ITenantContext tenantContext, IVendorPortalService service,
            CancellationToken ct) =>
        {
            var result = await service.UploadComplianceDocumentAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/vendor-portal/compliance/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("UploadComplianceDocument");

        vendorPortalGroup.MapPost("/compliance/verify", async (
            VerifyComplianceDocumentRequest request,
            ITenantContext tenantContext, IVendorPortalService service,
            CancellationToken ct) =>
        {
            var result = await service.VerifyComplianceDocumentAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("VerifyComplianceDocument");

        vendorPortalGroup.MapGet("/compliance/status", async (
            int? companyId,
            int? vendorId,
            ITenantContext tenantContext, IVendorPortalService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var vid = vendorId ?? 1;
            var result = await service.CheckVendorComplianceStatusAsync(cid, vid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("CheckVendorComplianceStatus");

        vendorPortalGroup.MapPost("/dock-appointments", async (
            ScheduleDockAppointmentRequest request,
            ITenantContext tenantContext, IVendorPortalService service,
            CancellationToken ct) =>
        {
            var result = await service.ScheduleDockAppointmentAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/vendor-portal/dock-appointments/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("ScheduleDockAppointment");

        vendorPortalGroup.MapPost("/dock-appointments/check-in", async (
            CheckInDockAppointmentRequest request,
            ITenantContext tenantContext, IVendorPortalService service,
            CancellationToken ct) =>
        {
            var result = await service.CheckInDockAppointmentAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("CheckInDockAppointment");

        vendorPortalGroup.MapGet("/dock-appointments", async (
            int? companyId,
            int? vendorId,
            ITenantContext tenantContext, IVendorPortalService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetDockAppointmentsAsync(cid, vendorId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetDockAppointments");

        vendorPortalGroup.MapPost("/pre-invoices", async (
            SubmitPreInvoiceRequest request,
            ITenantContext tenantContext, IVendorPortalService service,
            CancellationToken ct) =>
        {
            var result = await service.SubmitPreInvoiceAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/vendor-portal/pre-invoices/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("SubmitPreInvoice");

        vendorPortalGroup.MapGet("/pre-invoices", async (
            int? companyId,
            int? vendorId,
            ITenantContext tenantContext, IVendorPortalService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetPreInvoicesAsync(cid, vendorId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetPreInvoices");

        vendorPortalGroup.MapPost("/pre-invoices/{id:int}/authorize", async (
            int id,
            string? authorizedBy,
            ITenantContext tenantContext, IVendorPortalService service,
            CancellationToken ct) =>
        {
            var authUser = string.IsNullOrWhiteSpace(authorizedBy) ? "AUDITOR_CXP" : authorizedBy;
            var result = await service.AuthorizePreInvoiceAsync(id, authUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("AuthorizePreInvoice");

        vendorPortalGroup.MapPost("/pre-invoices/observations", async (
            AddSubmissionObservationRequest request,
            ITenantContext tenantContext, IVendorPortalService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateObservationAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/vendor-portal/pre-invoices/observations/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("AddPreInvoiceObservation");

        vendorPortalGroup.MapGet("/dashboard-summary", async (
            int? companyId,
            ITenantContext tenantContext, IVendorPortalService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetDashboardSummaryAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetVendorPortalDashboardSummary");

        MapAccountsLegacyParity(vendorPortalGroup);
        MapComplianceLegacyParity(vendorPortalGroup);
        VendorPortalEndpointsD0191PreInvoiceLegacyParity.MapD0191PreInvoiceLegacyParity(vendorPortalGroup);
        MapD01109EvidenceTypesLegacyParity(vendorPortalGroup);
        MapD01184PreInvoicesBrowseLegacyParity(vendorPortalGroup);

        return app;
    }

    private static int ResolveCompanyId(int? companyId, ITenantContext ctx) =>
        companyId.HasValue && companyId.Value > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
