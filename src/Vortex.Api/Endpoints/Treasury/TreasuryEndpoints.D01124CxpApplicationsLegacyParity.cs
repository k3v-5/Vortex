using System;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Treasury.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Treasury;

public static partial class TreasuryEndpoints
{
    private static void MapD01124CxpApplicationsLegacyParity(RouteGroupBuilder treasuryAccountsGroup)
    {
        treasuryAccountsGroup.MapGet("/legacy/cxp-accounting-applications", async (
            [FromQuery] bool? isSubBrowser,
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] string? beneficiaryFilter,
            [FromQuery] int? policyId,
            [FromQuery] string? reference,
            [FromQuery] string? concept,
            [FromQuery] string? invoiceFolio,
            [FromQuery] string? policyFolio,
            [FromQuery] string? status,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var res = await service.QueryAccountingCxpApplicationsLegacyAsync(
                cid, isSubBrowser ?? false, startDateUtc, endDateUtc, beneficiaryFilter,
                policyId, reference, concept, invoiceFolio, policyFolio, status, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Treasury_D01124_QueryAccountingCxpApps");

        treasuryAccountsGroup.MapPost("/legacy/cxp-accounting-applications", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            [FromBody] SaveAccountingCxpApplicationRequest request,
            IValidator<SaveAccountingCxpApplicationRequest> validator,
            ITenantContext tenantContext,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            var normalized = request with { CompanyId = cid };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError is not null) return validationError;

            var actor = EndpointTenantResolver.ResolveActor(request.User, tenantContext);
            var res = await service.SaveAccountingCxpApplicationLegacyAsync(cid, normalized, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Treasury_D01124_SaveAccountingCxpApp");

        treasuryAccountsGroup.MapPost("/legacy/cxp-accounting-applications/batch-apply", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            [FromBody] BatchApplyCxpAccountingRequest request,
            IValidator<BatchApplyCxpAccountingRequest> validator,
            ITenantContext tenantContext,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            var normalized = request with { CompanyId = cid };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError is not null) return validationError;

            var actor = EndpointTenantResolver.ResolveActor(request.User, tenantContext);
            var res = await service.BatchApplyCxpAccountingLegacyAsync(cid, normalized, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Treasury_D01124_BatchApplyAccountingCxpApps");

        treasuryAccountsGroup.MapGet("/legacy/cxp-order-applications", async (
            [FromQuery] int? vendorInvoiceId,
            [FromQuery] int? serviceOrderId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var res = await service.GetCxpOrderApplicationsGridLegacyAsync(cid, vendorInvoiceId, serviceOrderId, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Treasury_D01124_GetCxpOrderApps");

        treasuryAccountsGroup.MapPost("/legacy/cxp-order-applications", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            [FromBody] ApplyCxpToOrderRequest request,
            IValidator<ApplyCxpToOrderRequest> validator,
            ITenantContext tenantContext,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            var normalized = request with { CompanyId = cid };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError is not null) return validationError;

            var actor = EndpointTenantResolver.ResolveActor(request.User, tenantContext);
            var res = await service.ApplyCxpToOrderLegacyAsync(cid, normalized, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Treasury_D01124_ApplyCxpToOrder");

        treasuryAccountsGroup.MapPost("/legacy/cxp-order-applications/remove", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            [FromBody] RemoveCxpOrderApplicationRequest request,
            IValidator<RemoveCxpOrderApplicationRequest> validator,
            ITenantContext tenantContext,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            var normalized = request with { CompanyId = cid };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError is not null) return validationError;

            var actor = EndpointTenantResolver.ResolveActor(request.User, tenantContext);
            var res = await service.RemoveCxpOrderApplicationLegacyAsync(cid, normalized.ApplicationId, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Treasury_D01124_RemoveCxpOrderApp");

        treasuryAccountsGroup.MapGet("/legacy/invoice-payment-applications", async (
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] string? clientFilter,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var res = await service.QueryInvoicePaymentApplicationsLegacyAsync(cid, startDateUtc, endDateUtc, clientFilter, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Treasury_D01124_QueryInvoicePaymentApps");

        treasuryAccountsGroup.MapGet("/legacy/invoice-payment-applications/export", async (
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] string? clientFilter,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var res = await service.ExportInvoicePaymentApplicationsLegacyAsync(cid, startDateUtc, endDateUtc, clientFilter, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Treasury_D01124_ExportInvoicePaymentApps");
    }
}
