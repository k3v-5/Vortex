using System;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Settlement;

public static partial class PartnerSettlementEndpoints
{
    private static void MapAutorizacionLiquidacionesSociosLegacyParityEndpoints(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/authorizations/bases", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPartnerSettlementService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetPartnerSettlementOperatingBasesLegacyAsync(cid, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("PartnerSettlement_D01118_ListOperatingBases");

        group.MapGet("/legacy/authorizations", async (
            [FromQuery] int? companyId,
            [FromQuery] int? settlementId,
            [FromQuery] int? partnerId,
            [FromQuery] string? partnerName,
            [FromQuery] string? baseName,
            [FromQuery] string? createdByUser,
            [FromQuery] string? statusFilter,
            [FromQuery] DateTime? fromDateUtc,
            [FromQuery] DateTime? toDateUtc,
            [FromQuery] string? tripBitacoras,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPartnerSettlementService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var filter = new PartnerSettlementAuthorizationSearchFilterDto(
                cid, settlementId, partnerId, partnerName, baseName, createdByUser, statusFilter, fromDateUtc, toDateUtc, tripBitacoras);
            var res = await service.SearchPartnerSettlementsForAuthorizationLegacyAsync(filter, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("PartnerSettlement_D01118_SearchAuthorizations");

        group.MapPost("/legacy/authorizations", async (
            [FromBody] SavePartnerSettlementAuthorizationRecordLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPartnerSettlementService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var payload = request with
            {
                CompanyId = cid,
                User = EndpointTenantResolver.ResolveActor(request.User, tenantContext)
            };
            var res = await service.SavePartnerSettlementAuthorizationRecordLegacyAsync(payload, ct);
            return res.IsSuccess
                ? Results.Created($"/api/v1/partner-settlement/legacy/authorizations/{res.Value!.Id}", res.Value)
                : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("PartnerSettlement_D01118_SaveAuthorizationRecord");

        group.MapPost("/legacy/authorizations/authorize", async (
            [FromBody] AuthorizePartnerSettlementsBatchLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPartnerSettlementService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var payload = request with
            {
                CompanyId = cid,
                User = EndpointTenantResolver.ResolveActor(request.User, tenantContext)
            };
            var res = await service.AuthorizePartnerSettlementsBatchLegacyAsync(payload, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("PartnerSettlement_D01118_AuthorizeBatch");

        group.MapPost("/legacy/authorizations/{id:int}/deauthorize", async (
            int id,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPartnerSettlementService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var payload = new DeauthorizePartnerSettlementByIdLegacyRequest(
                cid,
                id,
                EndpointTenantResolver.ResolveActor(user, tenantContext));
            var res = await service.DeauthorizePartnerSettlementByIdLegacyAsync(payload, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("PartnerSettlement_D01118_DeauthorizeById");
    }
}
