using System;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Features.Procurement.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Procurement;

public static partial class PurchaseOrdersEndpoints
{
    private static void MapD01196PurchaseReportsLegacyParity(RouteGroupBuilder group)
    {
        // L1058 brwReporteComprasMaster.aspx
        group.MapGet("/legacy/master-report", async (
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] string? timeInterval,
            [FromQuery] string? groupBy,
            [FromQuery] string? supplierFilter,
            [FromQuery] string? excludeSupplierFilter,
            [FromQuery] string? productFilter,
            [FromQuery] string? excludeProductFilter,
            [FromQuery] string? requesterFilter,
            [FromQuery] string? excludeRequesterFilter,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IPurchaseOrderService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryPurchaseMasterReportLegacyAsync(
                resolvedCompanyId,
                startDateUtc,
                endDateUtc,
                timeInterval,
                groupBy,
                supplierFilter,
                excludeSupplierFilter,
                productFilter,
                excludeProductFilter,
                requesterFilter,
                excludeRequesterFilter,
                ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("PurchaseOrders_MasterReportD01196");

        // L1059 brwReporteComprasProveedor.aspx
        group.MapGet("/legacy/supplier-purchases-report", async (
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] int? supplierId,
            [FromQuery] string? supplierName,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IPurchaseOrderService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QuerySupplierPurchasesReportLegacyAsync(
                resolvedCompanyId,
                startDateUtc,
                endDateUtc,
                supplierId,
                supplierName,
                ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("PurchaseOrders_SupplierPurchasesReportD01196");
    }
}
