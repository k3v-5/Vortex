using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Features.FuelDiesel.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static partial class FuelDieselEndpoints
{
    private static void MapD01143DieselCxPAndInvoiceLegacyParity(RouteGroupBuilder group)
    {
        group.MapPut("/cxp-reconciliation/fuel-load", async (
            UpdateFuelLoadLitersOrPriceLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<UpdateFuelLoadLitersOrPriceLegacyRequest> validator,
            IFuelDieselService service,
            CancellationToken ct) =>
        {
            var normalized = request with
            {
                CompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext),
                User = EndpointTenantResolver.ResolveActor(request.User, tenantContext)
            };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError != null) return validationError;

            var result = await service.UpdateFuelLoadLitersOrPriceLegacyAsync(normalized, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("UpdateFuelLoadLitersOrPriceD01143");

        group.MapGet("/cxp-reconciliation/{cxPInvoiceId:int}/links", async (
            int cxPInvoiceId,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IFuelDieselService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var result = await service.ListFuelLoadsLinkedToCxPLegacyAsync(resolvedCompanyId, cxPInvoiceId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("ListFuelLoadsLinkedToCxPD01143");

        group.MapPost("/cxp-reconciliation/link", async (
            LinkFuelLoadsToCxPLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<LinkFuelLoadsToCxPLegacyRequest> validator,
            IFuelDieselService service,
            CancellationToken ct) =>
        {
            var normalized = request with
            {
                CompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext),
                User = EndpointTenantResolver.ResolveActor(request.User, tenantContext)
            };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError != null) return validationError;

            var result = await service.LinkFuelLoadsToCxPLegacyAsync(normalized, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("LinkFuelLoadsToCxPD01143");

        group.MapPost("/cxp-reconciliation/unlink", async (
            UnlinkFuelLoadsFromCxPLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<UnlinkFuelLoadsFromCxPLegacyRequest> validator,
            IFuelDieselService service,
            CancellationToken ct) =>
        {
            var normalized = request with
            {
                CompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext),
                User = EndpointTenantResolver.ResolveActor(request.User, tenantContext)
            };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError != null) return validationError;

            var result = await service.UnlinkFuelLoadsFromCxPLegacyAsync(normalized, ct);
            return result.IsSuccess ? Results.Ok(new { removedCount = result.Value }) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("UnlinkFuelLoadsFromCxPD01143");

        group.MapGet("/invoice-reconciliation/{vendorInvoiceId:int}/margin", async (
            int vendorInvoiceId,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IFuelDieselService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var result = await service.GetFuelInvoiceMarginEvaluationLegacyAsync(resolvedCompanyId, vendorInvoiceId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("GetFuelInvoiceMarginEvaluationD01143");

        group.MapPut("/invoice-reconciliation/commission", async (
            UpdateFuelInvoiceCommissionLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<UpdateFuelInvoiceCommissionLegacyRequest> validator,
            IFuelDieselService service,
            CancellationToken ct) =>
        {
            var normalized = request with
            {
                CompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext),
                User = EndpointTenantResolver.ResolveActor(request.User, tenantContext)
            };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError != null) return validationError;

            var result = await service.UpdateFuelInvoiceCommissionLegacyAsync(normalized, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("UpdateFuelInvoiceCommissionD01143");

        group.MapGet("/invoice-reconciliation/{vendorInvoiceId:int}/links", async (
            int vendorInvoiceId,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IFuelDieselService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var result = await service.ListFuelLoadsLinkedToVendorInvoiceLegacyAsync(resolvedCompanyId, vendorInvoiceId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("ListFuelLoadsLinkedToVendorInvoiceD01143");

        group.MapPost("/invoice-reconciliation/link", async (
            LinkFuelLoadsToVendorInvoiceLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<LinkFuelLoadsToVendorInvoiceLegacyRequest> validator,
            IFuelDieselService service,
            CancellationToken ct) =>
        {
            var normalized = request with
            {
                CompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext),
                User = EndpointTenantResolver.ResolveActor(request.User, tenantContext)
            };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError != null) return validationError;

            var result = await service.LinkFuelLoadsToVendorInvoiceLegacyAsync(normalized, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("LinkFuelLoadsToVendorInvoiceD01143");

        group.MapPost("/invoice-reconciliation/unlink", async (
            UnlinkFuelLoadsFromVendorInvoiceLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<UnlinkFuelLoadsFromVendorInvoiceLegacyRequest> validator,
            IFuelDieselService service,
            CancellationToken ct) =>
        {
            var normalized = request with
            {
                CompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext),
                User = EndpointTenantResolver.ResolveActor(request.User, tenantContext)
            };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError != null) return validationError;

            var result = await service.UnlinkFuelLoadsFromVendorInvoiceLegacyAsync(normalized, ct);
            return result.IsSuccess ? Results.Ok(new { removedCount = result.Value }) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("UnlinkFuelLoadsFromVendorInvoiceD01143");

        group.MapPost("/invoice-reconciliation/send-cxp", async (
            SendFuelInvoiceReconciliationToCxPLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<SendFuelInvoiceReconciliationToCxPLegacyRequest> validator,
            IFuelDieselService service,
            CancellationToken ct) =>
        {
            var normalized = request with
            {
                CompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext),
                User = EndpointTenantResolver.ResolveActor(request.User, tenantContext)
            };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError != null) return validationError;

            var result = await service.SendFuelInvoiceReconciliationToCxPLegacyAsync(normalized, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("SendFuelInvoiceReconciliationToCxPD01143");
    }
}
