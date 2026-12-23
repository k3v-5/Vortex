using System;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Features.TripLogistics.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static partial class TripLogisticsEndpoints
{
    private static void MapD01190FuelLoadsAndOrderLinksLegacyParity(RouteGroupBuilder tripLogisticsGroup)
    {
        tripLogisticsGroup.MapGet("/legacy/fuel-loads", async (
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            bool? showLinked,
            int? loadId,
            int? tripMasterLogId,
            string? vendorSearch,
            DateTime? startDateUtc,
            DateTime? endDateUtc,
            ITenantContext tenantContext,
            ITripLogisticsService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryFuelLoadsForBitacoraLegacyAsync(
                cid, showLinked ?? false, loadId, tripMasterLogId, vendorSearch, startDateUtc, endDateUtc, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("TripLogistics_D01190QueryFuelLoadsLegacy");

        tripLogisticsGroup.MapPost("/legacy/fuel-loads/assign", async (
            [FromBody] BatchAssignFuelLoadsBitacoraLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<BatchAssignFuelLoadsBitacoraLegacyRequest> validator,
            ITripLogisticsService service,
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

            var res = await service.AssignFuelLoadsToBitacoraLegacyAsync(req, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("TripLogistics_D01190AssignFuelLoadsLegacy");

        tripLogisticsGroup.MapPost("/legacy/fuel-loads/detach", async (
            [FromBody] BatchFuelLoadsActionLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ITripLogisticsService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            var req = request with
            {
                CompanyId = cid,
                User = string.IsNullOrWhiteSpace(request.User) ? tenantContext.CurrentUser : request.User
            };
            var res = await service.DetachFuelLoadsFromBitacoraLegacyAsync(req, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("TripLogistics_D01190DetachFuelLoadsLegacy");

        tripLogisticsGroup.MapPost("/legacy/fuel-loads/remove", async (
            [FromBody] BatchFuelLoadsActionLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ITripLogisticsService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            var req = request with
            {
                CompanyId = cid,
                User = string.IsNullOrWhiteSpace(request.User) ? tenantContext.CurrentUser : request.User
            };
            var res = await service.HideOrDeleteFuelLoadsLegacyAsync(req, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("TripLogistics_D01190RemoveFuelLoadsLegacy");

        tripLogisticsGroup.MapGet("/legacy/order-links", async (
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            int? customerOrderId,
            string? customerSearch,
            bool? showAlreadyLinked,
            ITenantContext tenantContext,
            ITripLogisticsService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryCustomerOrdersForTripLinkLegacyAsync(
                cid, customerOrderId, customerSearch, showAlreadyLinked ?? false, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("TripLogistics_D01190QueryOrderLinksLegacy");

        tripLogisticsGroup.MapPost("/legacy/order-links/assign", async (
            [FromBody] BatchLinkCustomerOrdersTripLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<BatchLinkCustomerOrdersTripLegacyRequest> validator,
            ITripLogisticsService service,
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

            var res = await service.LinkCustomerOrdersToTripLegacyAsync(req, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("TripLogistics_D01190AssignOrderLinksLegacy");

        tripLogisticsGroup.MapDelete("/legacy/order-links/{orderLinkId:int}", async (
            int orderLinkId,
            string? user,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ITripLogisticsService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var actor = string.IsNullOrWhiteSpace(user) ? tenantContext.CurrentUser : user;
            var res = await service.UnlinkCustomerOrderFromTripLegacyAsync(cid, orderLinkId, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("TripLogistics_D01190UnlinkOrderLegacy");
    }
}
