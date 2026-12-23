using System;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Billing;

public static partial class BillingCfdiEndpoints
{
    private static void MapD01202MasterInvoicesReportLegacyParity(RouteGroupBuilder group)
    {
        // L1095-L1097 brwReportefacturaMaster[_v2 / Completo].aspx
        group.MapGet("/legacy/master-invoices-report", async (
            [FromQuery] long? documentId,
            [FromQuery] string? customerNameOrRfc,
            [FromQuery] string? folio,
            [FromQuery] string? serie,
            [FromQuery] string? fiscalUuid,
            [FromQuery] string? tipoComprobante,
            [FromQuery] string? createdByUser,
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] string? dateFilterType,
            [FromQuery] int? statusMode,
            [FromQuery] bool? onlyPendingSatCancel,
            [FromQuery] string? additionalRefFilter,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IBillingAndCfdiService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryMasterInvoicesReportLegacyAsync(
                cid,
                documentId,
                customerNameOrRfc,
                folio,
                serie,
                fiscalUuid,
                tipoComprobante,
                createdByUser,
                startDateUtc,
                endDateUtc,
                dateFilterType ?? "EMISION",
                statusMode ?? 2,
                onlyPendingSatCancel ?? false,
                additionalRefFilter,
                ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("BillingCfdi_MasterInvoicesReportD01202");

        group.MapPost("/legacy/master-invoices-report/additional-data", async (
            [FromBody] UpdateMasterInvoiceAdditionalDataLegacyRequest request,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            IValidator<UpdateMasterInvoiceAdditionalDataLegacyRequest> validator,
            ITenantContext tenantContext,
            IBillingAndCfdiService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            var actor = EndpointTenantResolver.ResolveActor(user ?? request.PerformedBy, tenantContext);
            var normalized = request with { CompanyId = cid, PerformedBy = actor };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError is not null) return validationError;
            var res = await service.UpdateMasterInvoiceAdditionalDataLegacyAsync(normalized, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("BillingCfdi_UpdateMasterAdditionalDataD01202");

        group.MapPost("/legacy/master-invoices-report/{documentId:long}/cancel-policy", async (
            long documentId,
            [FromQuery] string? user,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IBillingAndCfdiService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var actor = EndpointTenantResolver.ResolveActor(user, tenantContext);
            var res = await service.CancelMasterInvoicePolicyLegacyAsync(cid, documentId, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("BillingCfdi_CancelMasterPolicyD01202");
    }
}
