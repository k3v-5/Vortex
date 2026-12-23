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
    private static void MapD01191TripAuthorizationsLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/trip-authorizations", async (
            int carrierId,
            int? filterMode,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IVendorAccountsPayableMatchingService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryTripsForInvoiceAuthorizationLegacyAsync(cid, carrierId, filterMode ?? 0, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("VendorPayable_D01191QueryTripAuthorizationsLegacy");

        group.MapPost("/legacy/trip-authorizations/validate-evidences", async (
            [FromBody] BatchTripIdsLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<BatchTripIdsLegacyRequest> validator,
            IVendorAccountsPayableMatchingService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            var req = request with { CompanyId = cid };
            var val = await validator.ValidateAsync(req, ct);
            if (!val.IsValid)
                return Results.ValidationProblem(val.ToDictionary());

            var actor = string.IsNullOrWhiteSpace(request.User) ? tenantContext.CurrentUser : request.User;
            var res = await service.SendTripsForEvidenceValidationLegacyAsync(cid, req, actor, ct);
            return res.IsSuccess ? Results.Ok(new { updatedCount = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("VendorPayable_D01191ValidateTripEvidencesLegacy");

        group.MapPost("/legacy/trip-authorizations/authorize", async (
            [FromBody] BatchTripIdsLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<BatchTripIdsLegacyRequest> validator,
            IVendorAccountsPayableMatchingService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            var req = request with { CompanyId = cid };
            var val = await validator.ValidateAsync(req, ct);
            if (!val.IsValid)
                return Results.ValidationProblem(val.ToDictionary());

            var actor = string.IsNullOrWhiteSpace(request.User) ? tenantContext.CurrentUser : request.User;
            var res = await service.BatchAuthorizeCarrierTripInvoicesLegacyAsync(cid, req, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("VendorPayable_D01191BatchAuthorizeTripsLegacy");
    }
}
