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

namespace Vortex.Api.Endpoints.Procurement;

public static partial class VendorInvoicingEndpoints
{
    private static void MapD01185ProcessVendorInvoicesLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/process-vendor-invoices", async (
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] string? fiscalUuid,
            [FromQuery] string? invoiceFolio,
            [FromQuery] string? series,
            [FromQuery] string? vendorRfc,
            [FromQuery] string? vendorName,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IVendorInvoicingService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.QueryVendorInvoicesToProcessLegacyAsync(
                cid, startDateUtc, endDateUtc, fiscalUuid, invoiceFolio, series, vendorRfc, vendorName, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res, false);
        }).RequireAuthorization().WithName("VendorInvoicing_D01185QueryToProcess");

        group.MapPost("/legacy/process-vendor-invoices/batch", async (
            [FromBody] ProcessVendorInvoicesBatchLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IValidator<ProcessVendorInvoicesBatchLegacyRequest> validator,
            IVendorInvoicingService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = EndpointTenantResolver.ResolveActor(request.User, tenantContext);
            var normalized = request with { CompanyId = cid, User = actor };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError != null) return validationError;
            var res = await service.ProcessVendorInvoicesBatchLegacyAsync(normalized, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("VendorInvoicing_D01185BatchProcess");
    }
}
