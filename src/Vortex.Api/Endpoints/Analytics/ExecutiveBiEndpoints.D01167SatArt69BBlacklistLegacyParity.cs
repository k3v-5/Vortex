using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Analytics;

public static partial class ExecutiveBiEndpoints
{
    private static void MapD01167SatArt69BBlacklistLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/sat-art69b-blacklist", async (
            string? search,
            string? satSituation,
            bool? onlyBlocked,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IExecutiveBiService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var result = await service.QuerySatArt69BBlacklistLegacyAsync(resolvedCompanyId, search, satSituation, onlyBlocked, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("QuerySatArt69BBlacklistD01167");

        group.MapPost("/sat-art69b-blacklist", async (
            UpsertSatArt69BBlacklistEntryLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IExecutiveBiService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(request.CompanyId > 0 ? request.CompanyId : companyId, headerCompanyId, null, tenantContext);
            var result = await service.UpsertSatArt69BBlacklistEntryLegacyAsync(request with { CompanyId = resolvedCompanyId }, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("UpsertSatArt69BBlacklistD01167");

        group.MapGet("/sat-art69b-blacklist/verify-rfc", async (
            string taxpayerRfc,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IExecutiveBiService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var result = await service.VerifySatArt69BRfcLegacyAsync(resolvedCompanyId, taxpayerRfc, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("VerifySatArt69BRfcD01167");
    }
}
