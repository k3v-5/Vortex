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
    private static void MapD01177VendorPoBrowseLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/vendor-purchase-orders", async (
            [FromQuery] int? companyId,
            [FromQuery] string? orderFolio,
            [FromQuery] string? supplierName,
            [FromQuery] string? requesterName,
            [FromQuery] string? status,
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] string? assignedUser,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.QueryVendorPurchaseOrdersLegacyAsync(
                cid, orderFolio, supplierName, requesterName, status, startDateUtc, endDateUtc, assignedUser, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Governance_D01177_QueryVendorPurchaseOrders");

        group.MapPost("/vendor-purchase-orders", async (
            [FromBody] SaveVendorPurchaseOrderBrowseLegacyRequest request,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(request.CompanyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.SaveVendorPurchaseOrderLegacyAsync(request with { CompanyId = cid }, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Governance_D01177_SaveVendorPurchaseOrder");
    }
}
