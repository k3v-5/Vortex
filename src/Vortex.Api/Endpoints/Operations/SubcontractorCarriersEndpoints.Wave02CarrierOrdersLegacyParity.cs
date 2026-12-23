using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Features.SubcontractorCarriers;
using Vortex.Application.Features.SubcontractorCarriers.Dtos;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static partial class SubcontractorCarriersEndpoints
{
    private static void MapWave02CarrierOrdersLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/carrier-orders-report", async (
            [FromQuery] int? carrierId,
            [FromQuery] string? orderFolio,
            [FromQuery] string? status,
            [FromQuery] string? currency,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ISubcontractorCarrierService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryCarrierOrdersReportWave02Async(cid, carrierId, orderFolio, status, currency, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("SubcontractorCarriers_CarrierOrdersReportWave02");

        group.MapPost("/legacy/carrier-orders-report/relate", async (
            [FromBody] RelateOrderCarrierWave02Request request,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            IValidator<RelateOrderCarrierWave02Request> validator,
            ITenantContext tenantContext,
            ISubcontractorCarrierService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var actor = EndpointTenantResolver.ResolveActor(user ?? request.PerformedBy, tenantContext);
            var normalized = request with { PerformedBy = actor };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError is not null) return validationError;
            var res = await service.RelateOrderCarrierWave02Async(cid, normalized, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("SubcontractorCarriers_RelateOrderCarrierWave02");

        group.MapPost("/legacy/carrier-orders-report/{agreementId:int}/authorize", async (
            int agreementId,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ISubcontractorCarrierService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var actor = EndpointTenantResolver.ResolveActor(user, tenantContext);
            var res = await service.AuthorizeCarrierOrderWave02Async(cid, agreementId, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("SubcontractorCarriers_AuthorizeCarrierOrderWave02");

        group.MapPost("/legacy/carrier-orders-report/{agreementId:int}/cancel", async (
            int agreementId,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ISubcontractorCarrierService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var actor = EndpointTenantResolver.ResolveActor(user, tenantContext);
            var res = await service.CancelCarrierOrderWave02Async(cid, agreementId, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("SubcontractorCarriers_CancelCarrierOrderWave02");
    }
}
