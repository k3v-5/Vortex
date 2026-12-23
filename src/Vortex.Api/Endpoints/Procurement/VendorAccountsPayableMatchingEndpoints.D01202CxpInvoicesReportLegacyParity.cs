using System;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Features.VendorAccountsPayableMatching.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Procurement;

public static partial class VendorAccountsPayableMatchingEndpoints
{
    private static void MapD01202CxpInvoicesReportLegacyParity(RouteGroupBuilder group)
    {
        // L1098-L1099 brwReporteFacturasCXP[_2].aspx
        group.MapGet("/legacy/cxp-invoices-report", async (
            [FromQuery] string? status,
            [FromQuery] int? invoiceId,
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] string? serie,
            [FromQuery] string? folio,
            [FromQuery] string? fiscalUuid,
            [FromQuery] int? beneficiaryId,
            [FromQuery] string? vendorName,
            [FromQuery] string? conceptName,
            [FromQuery] string? referenceNote,
            [FromQuery] DateTime? dueStartDateUtc,
            [FromQuery] DateTime? dueEndDateUtc,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IVendorAccountsPayableMatchingService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryCxpInvoicesReportLegacyAsync(
                cid,
                status,
                invoiceId,
                startDateUtc,
                endDateUtc,
                serie,
                folio,
                fiscalUuid,
                beneficiaryId,
                vendorName,
                conceptName,
                referenceNote,
                dueStartDateUtc,
                dueEndDateUtc,
                ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("VendorPayable_CxpInvoicesReportD01202");

        group.MapPost("/legacy/cxp-invoices-report/decide-validation", async (
            [FromBody] DecideVendorSubmittedCxpInvoiceLegacyRequest request,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            IValidator<DecideVendorSubmittedCxpInvoiceLegacyRequest> validator,
            ITenantContext tenantContext,
            IVendorAccountsPayableMatchingService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            var actor = EndpointTenantResolver.ResolveActor(user ?? request.PerformedBy, tenantContext);
            var normalized = request with { CompanyId = cid, PerformedBy = actor };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError is not null) return validationError;
            var res = await service.DecideVendorSubmittedCxpInvoiceLegacyAsync(normalized, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("VendorPayable_DecideCxpValidationD01202");

        group.MapPost("/legacy/cxp-invoices-report/schedule-payment", async (
            [FromBody] ScheduleCxpPaymentWithAdvanceLegacyRequest request,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            IValidator<ScheduleCxpPaymentWithAdvanceLegacyRequest> validator,
            ITenantContext tenantContext,
            IVendorAccountsPayableMatchingService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            var actor = EndpointTenantResolver.ResolveActor(user ?? request.PerformedBy, tenantContext);
            var normalized = request with { CompanyId = cid, PerformedBy = actor };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError is not null) return validationError;
            var res = await service.ScheduleCxpInvoicePaymentLegacyAsync(normalized, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("VendorPayable_ScheduleCxpPaymentD01202");

        group.MapPost("/legacy/cxp-invoices-report/contra-receipt", async (
            [FromBody] GenerateCxpContraReceiptLegacyRequest request,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            IValidator<GenerateCxpContraReceiptLegacyRequest> validator,
            ITenantContext tenantContext,
            IVendorAccountsPayableMatchingService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            var actor = EndpointTenantResolver.ResolveActor(user ?? request.PerformedBy, tenantContext);
            var normalized = request with { CompanyId = cid, PerformedBy = actor };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError is not null) return validationError;
            var res = await service.GenerateCxpBatchContraReceiptLegacyAsync(normalized, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("VendorPayable_GenerateCxpContraReceiptD01202");

        group.MapPost("/legacy/cxp-invoices-report/comments", async (
            [FromBody] AddCxpInvoiceCommentLegacyRequest request,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            IValidator<AddCxpInvoiceCommentLegacyRequest> validator,
            ITenantContext tenantContext,
            IVendorAccountsPayableMatchingService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            var actor = EndpointTenantResolver.ResolveActor(user ?? request.PerformedBy, tenantContext);
            var normalized = request with { CompanyId = cid, PerformedBy = actor };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError is not null) return validationError;
            var res = await service.AddCxpInvoiceCommentLegacyAsync(normalized, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("VendorPayable_AddCxpCommentD01202");

        group.MapGet("/legacy/cxp-invoices-report/{invoiceId:int}/comments", async (
            int invoiceId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IVendorAccountsPayableMatchingService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.ListCxpInvoiceCommentsLegacyAsync(cid, invoiceId, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("VendorPayable_ListCxpCommentsD01202");
    }
}
