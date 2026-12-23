using System;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Features.OperatorTripSettlements.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Settlement;

public static partial class OperatorTripSettlementsEndpoints
{
    private static void MapAutorizaCambiosLiquidacionesLegacyParityEndpoints(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/modification-authorizations", async (
            [FromQuery] int? companyId,
            [FromQuery] DateTime? referenceUtc,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IOperatorTripSettlementService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.ListPendingSettlementModificationRequestsLegacyAsync(cid, referenceUtc, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("OperatorSettlements_D01118_ListPendingModifications");

        group.MapPost("/legacy/modification-authorizations", async (
            [FromBody] CreateSettlementModificationAuthorizationLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IOperatorTripSettlementService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var payload = request with
            {
                CompanyId = cid,
                User = EndpointTenantResolver.ResolveActor(request.User, tenantContext)
            };
            var res = await service.CreateSettlementModificationRequestLegacyAsync(payload, ct);
            return res.IsSuccess
                ? Results.Created($"/api/v1/operator-trip-settlements/legacy/modification-authorizations/{res.Value!.Id}", res.Value)
                : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("OperatorSettlements_D01118_CreateModificationRequest");

        group.MapPut("/legacy/modification-authorizations/{id:int}/status", async (
            int id,
            [FromBody] ResolveSettlementModificationAuthorizationLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IOperatorTripSettlementService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var payload = request with
            {
                Id = id,
                CompanyId = cid,
                User = EndpointTenantResolver.ResolveActor(request.User, tenantContext)
            };
            var res = await service.ResolveSettlementModificationRequestLegacyAsync(payload, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("OperatorSettlements_D01118_ResolveModificationRequest");
    }
}
