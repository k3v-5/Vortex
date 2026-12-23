using System;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Billing.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Billing;

public static partial class InvoicesEndpoints
{
    private static void MapD01169CfdiStampingMonitorLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/cfdi-stamping-monitor", async (
            DateTime? startDateUtc,
            DateTime? endDateUtc,
            string? sealingStatus,
            string? search,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IInvoiceService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var result = await service.QueryCfdiStampingMonitorLegacyAsync(
                resolvedCompanyId, startDateUtc, endDateUtc, sealingStatus, search, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("QueryCfdiStampingMonitorD01169");

        group.MapPost("/cfdi-stamping-monitor", async (
            [FromBody] RecordCfdiStampingAttemptLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IInvoiceService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(request.CompanyId > 0 ? request.CompanyId : companyId, headerCompanyId, null, tenantContext);
            var result = await service.RecordCfdiStampingAttemptLegacyAsync(
                request with { CompanyId = resolvedCompanyId }, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("RecordCfdiStampingAttemptD01169");
    }
}
