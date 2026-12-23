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
    private static void MapD01170PendingDocsMonitorLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/pending-support-docs", async (
            string? baseName,
            string? bitacoraFolio,
            string? unitCode,
            string? operatorName,
            DateTime? startDateUtc,
            DateTime? endDateUtc,
            bool? onlyMissing,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IInvoiceService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var result = await service.QueryPendingDeliverySupportDocsLegacyAsync(
                resolvedCompanyId, baseName, bitacoraFolio, unitCode, operatorName, startDateUtc, endDateUtc, onlyMissing, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("QueryPendingDeliverySupportDocsD01170");

        group.MapPost("/pending-support-docs", async (
            [FromBody] SavePendingDeliverySupportDocLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IInvoiceService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(request.CompanyId > 0 ? request.CompanyId : companyId, headerCompanyId, null, tenantContext);
            var result = await service.SavePendingDeliverySupportDocLegacyAsync(request with { CompanyId = resolvedCompanyId }, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("SavePendingDeliverySupportDocD01170");

        group.MapPost("/pending-support-docs/{recordId:int}/authorize", async (
            int recordId,
            string? user,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IInvoiceService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var result = await service.AuthorizePendingDeliverySupportDocLegacyAsync(resolvedCompanyId, recordId, user ?? tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("AuthorizePendingDeliverySupportDocD01170");

        group.MapDelete("/pending-support-docs/{recordId:int}", async (
            int recordId,
            string? user,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IInvoiceService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var result = await service.DeletePendingDeliverySupportDocLegacyAsync(resolvedCompanyId, recordId, user ?? tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Ok(new { deleted = result.Value }) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("DeletePendingDeliverySupportDocD01170");
    }
}
