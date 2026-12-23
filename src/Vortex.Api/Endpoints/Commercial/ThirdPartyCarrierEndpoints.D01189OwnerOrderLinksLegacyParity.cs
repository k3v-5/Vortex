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

namespace Vortex.Api.Endpoints.Commercial;

public static partial class ThirdPartyCarrierEndpoints
{
    private static void MapD01189OwnerOrderLinksLegacyParity(RouteGroupBuilder carrierGroup)
    {
        carrierGroup.MapGet("/legacy/owner-order-links/candidates", async (
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            int? ownerId,
            int? orderId,
            string? purchaseOrderRef,
            ITenantContext tenantContext,
            IThirdPartyCarrierService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryOrdersForOwnerLinkLegacyAsync(cid, ownerId, orderId, purchaseOrderRef, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("ThirdPartyCarriers_D01189OrderCandidatesLegacy");

        carrierGroup.MapGet("/legacy/owner-order-links", async (
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            int ownerId,
            int? orderId,
            string? purchaseOrderRef,
            ITenantContext tenantContext,
            IThirdPartyCarrierService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.ListOwnerLinkedOrdersLegacyAsync(cid, ownerId, orderId, purchaseOrderRef, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("ThirdPartyCarriers_D01189ListOwnerOrdersLegacy");

        carrierGroup.MapPost("/legacy/owner-order-links", async (
            [FromBody] RelateOrderOwnerLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<RelateOrderOwnerLegacyRequest> validator,
            IThirdPartyCarrierService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            var req = request with
            {
                CompanyId = cid,
                User = string.IsNullOrWhiteSpace(request.User) ? tenantContext.CurrentUser : request.User
            };
            var val = await validator.ValidateAsync(req, ct);
            if (!val.IsValid)
                return Results.ValidationProblem(val.ToDictionary());

            var res = await service.LinkOrderToOwnerLegacyAsync(req, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("ThirdPartyCarriers_D01189LinkOwnerOrderLegacy");

        carrierGroup.MapPost("/legacy/owner-order-links/unlink", async (
            [FromBody] RelateOrderOwnerLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IThirdPartyCarrierService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            var req = request with
            {
                CompanyId = cid,
                User = string.IsNullOrWhiteSpace(request.User) ? tenantContext.CurrentUser : request.User
            };
            var res = await service.UnlinkOrderFromOwnerLegacyAsync(req, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("ThirdPartyCarriers_D01189UnlinkOwnerOrderLegacy");
    }
}
