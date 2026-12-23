using System;
using System.Threading;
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
    private static void MapD01171PettyCashReplenishmentLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/petty-cash-replenishment-history", async (
            string? status,
            DateTime? startDateUtc,
            DateTime? endDateUtc,
            string? pettyCashBoxName,
            string? userFilter,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var result = await service.QueryPettyCashReplenishmentHistoryLegacyAsync(
                resolvedCompanyId, status, startDateUtc, endDateUtc, pettyCashBoxName, userFilter, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("QueryPettyCashReplenishmentHistoryD01171");

        group.MapPost("/petty-cash-replenishment-history", async (
            [FromBody] SavePettyCashReplenishmentHistoryLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(request.CompanyId > 0 ? request.CompanyId : companyId, headerCompanyId, null, tenantContext);
            var result = await service.SavePettyCashReplenishmentHistoryLegacyAsync(request with { CompanyId = resolvedCompanyId }, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("SavePettyCashReplenishmentHistoryD01171");

        group.MapPost("/petty-cash-replenishment-history/{recordId:int}/decide", async (
            int recordId,
            bool authorize,
            string? user,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var result = await service.DecidePettyCashReplenishmentHistoryLegacyAsync(
                resolvedCompanyId, recordId, authorize, user ?? tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("DecidePettyCashReplenishmentHistoryD01171");

        group.MapGet("/petty-cash-replenishments", async (
            DateTime? startDateUtc,
            DateTime? endDateUtc,
            string? pettyCashBoxName,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var result = await service.QueryPettyCashReplenishmentQueueLegacyAsync(
                resolvedCompanyId, false, startDateUtc, endDateUtc, pettyCashBoxName, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("QueryPettyCashReplenishmentsD01171");

        group.MapGet("/petty-cash-unreplenished", async (
            DateTime? startDateUtc,
            DateTime? endDateUtc,
            string? pettyCashBoxName,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var result = await service.QueryPettyCashReplenishmentQueueLegacyAsync(
                resolvedCompanyId, true, startDateUtc, endDateUtc, pettyCashBoxName, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("QueryPettyCashUnreplenishedD01171");

        group.MapPost("/petty-cash-replenishments", async (
            [FromBody] SavePettyCashReplenishmentQueueLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(request.CompanyId > 0 ? request.CompanyId : companyId, headerCompanyId, null, tenantContext);
            var result = await service.SavePettyCashReplenishmentQueueLegacyAsync(request with { CompanyId = resolvedCompanyId }, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("SavePettyCashReplenishmentQueueD01171");

        group.MapPost("/petty-cash-replenishments/batch", async (
            [FromBody] GeneratePettyCashReplenishmentBatchLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(request.CompanyId > 0 ? request.CompanyId : companyId, headerCompanyId, null, tenantContext);
            var result = await service.GeneratePettyCashReplenishmentBatchLegacyAsync(request with { CompanyId = resolvedCompanyId }, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("GeneratePettyCashReplenishmentBatchD01171");
    }
}
