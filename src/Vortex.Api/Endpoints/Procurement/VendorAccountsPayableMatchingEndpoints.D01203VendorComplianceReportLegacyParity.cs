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
    private static void MapD01203VendorComplianceReportLegacyParity(RouteGroupBuilder group)
    {
        // L1102 brwReporteFacturasProveedor.aspx
        group.MapGet("/legacy/vendor-invoices-compliance-report", async (
            [FromQuery] string? fiscalUuid,
            [FromQuery] string? folio,
            [FromQuery] string? serie,
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] string? vendorRfc,
            [FromQuery] string? vendorName,
            [FromQuery] string? status,
            [FromQuery] bool? hasPdf,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IVendorAccountsPayableMatchingService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryVendorInvoicesComplianceReportLegacyAsync(
                cid,
                fiscalUuid,
                folio,
                serie,
                startDateUtc,
                endDateUtc,
                vendorRfc,
                vendorName,
                status,
                hasPdf,
                ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("VendorPayable_ComplianceReportD01203");

        group.MapPost("/legacy/vendor-invoices-compliance-report/toggle-applicable", async (
            [FromBody] ToggleVendorInvoiceApplicableLegacyRequest request,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            IValidator<ToggleVendorInvoiceApplicableLegacyRequest> validator,
            ITenantContext tenantContext,
            IVendorAccountsPayableMatchingService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            var actor = EndpointTenantResolver.ResolveActor(user ?? request.PerformedBy, tenantContext);
            var normalized = request with { CompanyId = cid, PerformedBy = actor };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError is not null) return validationError;
            var res = await service.ToggleVendorInvoiceApplicableStatusLegacyAsync(normalized, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("VendorPayable_ToggleComplianceApplicableD01203");
    }
}
