using System;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Governance.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Security;

public static partial class CorporateGovernanceEndpoints
{
    private static void MapD01170VendorInvoiceMonitorLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/vendor-invoice-status-monitor", async (
            DateTime? startDateUtc,
            DateTime? endDateUtc,
            string? approvalStatus,
            int? vendorId,
            bool? isExternalVendorUser,
            int? externalVendorId,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var result = await service.QueryVendorInvoiceStatusMonitorLegacyAsync(
                resolvedCompanyId, startDateUtc, endDateUtc, approvalStatus, vendorId,
                isExternalVendorUser ?? false, externalVendorId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("QueryVendorInvoiceStatusMonitorD01170");

        group.MapGet("/vendor-invoice-full-monitor", async (
            DateTime? startDateUtc,
            DateTime? endDateUtc,
            string? approvalStatus,
            int? vendorId,
            bool? isExternalVendorUser,
            int? externalVendorId,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var result = await service.QueryVendorInvoiceFullMonitorLegacyAsync(
                resolvedCompanyId, startDateUtc, endDateUtc, approvalStatus, vendorId,
                isExternalVendorUser ?? false, externalVendorId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("QueryVendorInvoiceFullMonitorD01170");

        group.MapPost("/vendor-invoice-status-monitor", async (
            [FromBody] SaveVendorInvoiceStatusMonitorLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(request.CompanyId > 0 ? request.CompanyId : companyId, headerCompanyId, null, tenantContext);
            var result = await service.SaveVendorInvoiceStatusMonitorLegacyAsync(request with { CompanyId = resolvedCompanyId }, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("SaveVendorInvoiceStatusMonitorD01170");
    }
}
