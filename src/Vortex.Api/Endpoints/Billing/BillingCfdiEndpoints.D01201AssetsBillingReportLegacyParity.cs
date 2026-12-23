using System;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Billing;

public static partial class BillingCfdiEndpoints
{
    private static void MapD01201AssetsBillingReportLegacyParity(RouteGroupBuilder group)
    {
        // L1090 brwReporteFacturacionActivos.aspx
        group.MapGet("/legacy/assets-billing-report", async (
            [FromQuery] long? documentId,
            [FromQuery] string? customerNameOrRfc,
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] string? folio,
            [FromQuery] string? serie,
            [FromQuery] string? createdByUser,
            [FromQuery] bool? includeMxn,
            [FromQuery] bool? includeUsd,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IBillingAndCfdiService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryAssetsBillingReportLegacyAsync(
                cid,
                documentId,
                customerNameOrRfc,
                startDateUtc,
                endDateUtc,
                folio,
                serie,
                createdByUser,
                includeMxn ?? true,
                includeUsd ?? true,
                ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("BillingCfdi_AssetsBillingReportD01201");

        group.MapPost("/legacy/assets-billing-report/{documentId:long}/recover", async (
            long documentId,
            [FromQuery] string? user,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IBillingAndCfdiService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var actor = EndpointTenantResolver.ResolveActor(user, tenantContext);
            var res = await service.RecoverCanceledAssetCfdiPolicyLegacyAsync(cid, documentId, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("BillingCfdi_RecoverAssetCfdiD01201");
    }
}
