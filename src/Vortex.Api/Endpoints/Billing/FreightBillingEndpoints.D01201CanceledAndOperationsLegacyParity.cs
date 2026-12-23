using System;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Features.FreightBilling.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Billing;

public static partial class FreightBillingEndpoints
{
    private static void MapD01201CanceledAndOperationsLegacyParity(RouteGroupBuilder group)
    {
        // L1088 brwReporteFacturaCanceladas.aspx
        group.MapGet("/legacy/canceled-invoices-report", async (
            [FromQuery] int? invoiceId,
            [FromQuery] string? customerName,
            [FromQuery] string? folio,
            [FromQuery] string? serie,
            [FromQuery] string? modifiedByUser,
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] string? cancellationMessage,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IFreightBillingService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryCanceledInvoicesReportLegacyAsync(
                cid,
                invoiceId,
                customerName,
                folio,
                serie,
                modifiedByUser,
                startDateUtc,
                endDateUtc,
                cancellationMessage,
                ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("FreightBilling_CanceledInvoicesReportD01201");

        group.MapPost("/legacy/canceled-invoices-report/refresh-status", async (
            [FromBody] RefreshCanceledInvoiceSatStatusLegacyRequest request,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            IValidator<RefreshCanceledInvoiceSatStatusLegacyRequest> validator,
            ITenantContext tenantContext,
            IFreightBillingService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            var actor = EndpointTenantResolver.ResolveActor(user ?? request.PerformedBy, tenantContext);
            var normalized = request with { CompanyId = cid, PerformedBy = actor };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError is not null) return validationError;
            var res = await service.RefreshCanceledInvoiceSatStatusLegacyAsync(normalized, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("FreightBilling_RefreshCanceledStatusD01201");

        group.MapPost("/legacy/canceled-invoices-report/cancel", async (
            [FromBody] SendInvoiceCancellationLegacyRequest request,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            IValidator<SendInvoiceCancellationLegacyRequest> validator,
            ITenantContext tenantContext,
            IFreightBillingService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            var actor = EndpointTenantResolver.ResolveActor(user ?? request.PerformedBy, tenantContext);
            var normalized = request with { CompanyId = cid, PerformedBy = actor };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError is not null) return validationError;
            var res = await service.SendInvoiceCancellationWithPaymentGuardLegacyAsync(normalized, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("FreightBilling_CancelWithPaymentGuardD01201");

        // L1089 brwReporteFacturacion.aspx
        group.MapGet("/legacy/billing-operations-report", async (
            [FromQuery] int? invoiceId,
            [FromQuery] int? customerId,
            [FromQuery] string? serie,
            [FromQuery] string? folio,
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] string? createdByUser,
            [FromQuery] bool? hasRevisionDate,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IFreightBillingService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryBillingOperationsReportLegacyAsync(
                cid,
                invoiceId,
                customerId,
                serie,
                folio,
                startDateUtc,
                endDateUtc,
                createdByUser,
                hasRevisionDate,
                ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("FreightBilling_BillingOperationsReportD01201");

        group.MapPost("/legacy/billing-operations-report/control-metadata", async (
            [FromBody] UpdateBillingInvoiceControlMetadataLegacyRequest request,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            IValidator<UpdateBillingInvoiceControlMetadataLegacyRequest> validator,
            ITenantContext tenantContext,
            IFreightBillingService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            var actor = EndpointTenantResolver.ResolveActor(user ?? request.PerformedBy, tenantContext);
            var normalized = request with { CompanyId = cid, PerformedBy = actor };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError is not null) return validationError;
            var res = await service.UpdateBillingInvoiceControlMetadataLegacyAsync(normalized, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("FreightBilling_UpdateBillingControlMetadataD01201");

        group.MapPost("/legacy/billing-operations-report/batch-contra-receipt", async (
            [FromBody] GenerateBatchContraReceiptFromBillingLegacyRequest request,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            IValidator<GenerateBatchContraReceiptFromBillingLegacyRequest> validator,
            ITenantContext tenantContext,
            IFreightBillingService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            var actor = EndpointTenantResolver.ResolveActor(user ?? request.PerformedBy, tenantContext);
            var normalized = request with { CompanyId = cid, PerformedBy = actor };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError is not null) return validationError;
            var res = await service.GenerateBatchContraReceiptFromBillingReportLegacyAsync(normalized, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("FreightBilling_GenerateBatchContraReceiptD01201");
    }
}
