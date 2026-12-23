using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Features.FleetMaster.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Fleet;

public static partial class FleetUnitsEndpoints
{
    private static void MapD01143LeaseAndFuelBitacoraLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/lease-invoice-reconciliation/{vendorInvoiceId:int}/margin", async (
            int vendorInvoiceId,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var result = await service.GetLeaseInvoiceMarginSummaryLegacyAsync(resolvedCompanyId, vendorInvoiceId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("GetLeaseInvoiceMarginSummaryD01143");

        group.MapGet("/lease-invoice-reconciliation/{vendorInvoiceId:int}/units", async (
            int vendorInvoiceId,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var result = await service.ListLeaseInvoiceLinkedUnitsLegacyAsync(resolvedCompanyId, vendorInvoiceId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("ListLeaseInvoiceLinkedUnitsD01143");

        group.MapPost("/lease-invoice-reconciliation/link", async (
            LinkLeaseUnitToInvoiceLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<LinkLeaseUnitToInvoiceLegacyRequest> validator,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var normalized = request with
            {
                CompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext),
                User = EndpointTenantResolver.ResolveActor(request.User, tenantContext)
            };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError != null) return validationError;

            var result = await service.LinkLeaseUnitToInvoiceLegacyAsync(normalized, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("LinkLeaseUnitToInvoiceD01143");

        group.MapPost("/lease-invoice-reconciliation/unlink", async (
            UnlinkLeaseUnitsFromInvoiceLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<UnlinkLeaseUnitsFromInvoiceLegacyRequest> validator,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var normalized = request with
            {
                CompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext),
                User = EndpointTenantResolver.ResolveActor(request.User, tenantContext)
            };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError != null) return validationError;

            var result = await service.UnlinkLeaseUnitsFromInvoiceLegacyAsync(normalized, ct);
            return result.IsSuccess ? Results.Ok(new { removedCount = result.Value }) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("UnlinkLeaseUnitsFromInvoiceD01143");

        group.MapPost("/lease-invoice-reconciliation/send-cxp", async (
            SendLeaseInvoiceToCxPLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<SendLeaseInvoiceToCxPLegacyRequest> validator,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var normalized = request with
            {
                CompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext),
                User = EndpointTenantResolver.ResolveActor(request.User, tenantContext)
            };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError != null) return validationError;

            var result = await service.SendLeaseInvoiceToCxPLegacyAsync(normalized, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("SendLeaseInvoiceToCxPD01143");

        group.MapGet("/fuel-bitacora-reconciliation/{fuelLoadingEventId:int}/links", async (
            int fuelLoadingEventId,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var result = await service.ListFuelLoadTripBitacoraLinksLegacyAsync(resolvedCompanyId, fuelLoadingEventId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("ListFuelLoadTripBitacoraLinksD01143");

        group.MapPost("/fuel-bitacora-reconciliation/link", async (
            LinkFuelLoadToTripBitacorasLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<LinkFuelLoadToTripBitacorasLegacyRequest> validator,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var normalized = request with
            {
                CompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext),
                User = EndpointTenantResolver.ResolveActor(request.User, tenantContext)
            };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError != null) return validationError;

            var result = await service.LinkFuelLoadToTripBitacorasLegacyAsync(normalized, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("LinkFuelLoadToTripBitacorasD01143");

        group.MapPost("/fuel-bitacora-reconciliation/unlink", async (
            UnlinkFuelLoadTripBitacorasLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<UnlinkFuelLoadTripBitacorasLegacyRequest> validator,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var normalized = request with
            {
                CompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext),
                User = EndpointTenantResolver.ResolveActor(request.User, tenantContext)
            };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError != null) return validationError;

            var result = await service.UnlinkFuelLoadTripBitacorasLegacyAsync(normalized, ct);
            return result.IsSuccess ? Results.Ok(new { removedCount = result.Value }) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("UnlinkFuelLoadTripBitacorasD01143");
    }
}
