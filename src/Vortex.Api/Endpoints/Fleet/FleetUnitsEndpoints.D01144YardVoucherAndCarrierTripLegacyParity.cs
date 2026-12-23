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
    private static void MapD01144YardVoucherAndCarrierTripLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/yard-maneuver-reconciliation/{vendorInvoiceId:int}/links", async (
            int vendorInvoiceId,
            int? orderId,
            string? containerNumber,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var result = await service.ListYardManeuverVoucherLinksLegacyAsync(resolvedCompanyId, vendorInvoiceId, orderId, containerNumber, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("ListYardManeuverVoucherLinksD01144");

        group.MapPost("/yard-maneuver-reconciliation/link", async (
            LinkYardManeuverVouchersToInvoiceLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<LinkYardManeuverVouchersToInvoiceLegacyRequest> validator,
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

            var result = await service.LinkYardManeuverVouchersToInvoiceLegacyAsync(normalized, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("LinkYardManeuverVouchersToInvoiceD01144");

        group.MapPost("/yard-maneuver-reconciliation/unlink", async (
            UnlinkYardManeuverVouchersFromInvoiceLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<UnlinkYardManeuverVouchersFromInvoiceLegacyRequest> validator,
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

            var result = await service.UnlinkYardManeuverVouchersFromInvoiceLegacyAsync(normalized, ct);
            return result.IsSuccess ? Results.Ok(new { removedCount = result.Value }) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("UnlinkYardManeuverVouchersFromInvoiceD01144");

        group.MapPost("/yard-maneuver-reconciliation/send-cxp", async (
            SendYardManeuverVoucherInvoiceToCxPLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<SendYardManeuverVoucherInvoiceToCxPLegacyRequest> validator,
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

            var result = await service.SendYardManeuverVoucherInvoiceToCxPLegacyAsync(normalized, ct);
            return result.IsSuccess ? Results.Ok(new { sentCount = result.Value }) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("SendYardManeuverVoucherInvoiceToCxPD01144");

        group.MapGet("/permit-carrier-trip-reconciliation/{vendorInvoiceId:int}/links", async (
            int vendorInvoiceId,
            int? orderId,
            string? containerNumber,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var result = await service.ListPermitCarrierTripLinksLegacyAsync(resolvedCompanyId, vendorInvoiceId, orderId, containerNumber, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("ListPermitCarrierTripLinksD01144");

        group.MapPost("/permit-carrier-trip-reconciliation/link", async (
            LinkPermitCarrierTripsToInvoiceLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<LinkPermitCarrierTripsToInvoiceLegacyRequest> validator,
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

            var result = await service.LinkPermitCarrierTripsToInvoiceLegacyAsync(normalized, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("LinkPermitCarrierTripsToInvoiceD01144");

        group.MapPost("/permit-carrier-trip-reconciliation/unlink", async (
            UnlinkPermitCarrierTripsFromInvoiceLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<UnlinkPermitCarrierTripsFromInvoiceLegacyRequest> validator,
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

            var result = await service.UnlinkPermitCarrierTripsFromInvoiceLegacyAsync(normalized, ct);
            return result.IsSuccess ? Results.Ok(new { removedCount = result.Value }) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("UnlinkPermitCarrierTripsFromInvoiceD01144");
    }
}
