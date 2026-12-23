using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Procurement;

public static partial class WarehouseInventoryEndpoints
{
    private static void MapD01199ReorderPointReportLegacyParity(RouteGroupBuilder group)
    {
        // L1080 brwReportedeReorden.aspx
        group.MapGet("/legacy/reorder-point-report", async (
            [FromQuery] string? productFilter,
            [FromQuery] decimal? maxCurrentStock,
            [FromQuery] bool? onlyNegativeStock,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IWarehouseInventoryService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryReorderPointReportLegacyAsync(
                cid,
                productFilter,
                maxCurrentStock,
                onlyNegativeStock ?? false,
                ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Warehouse_ReorderPointReportD01199");

        group.MapPost("/legacy/reorder-point-report/generate-requisition", async (
            [FromBody] GenerateReorderRequisitionLegacyRequest request,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            IValidator<GenerateReorderRequisitionLegacyRequest> validator,
            ITenantContext tenantContext,
            IWarehouseInventoryService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            var actor = EndpointTenantResolver.ResolveActor(user ?? request.PerformedBy, tenantContext);
            var normalized = request with { CompanyId = cid, PerformedBy = actor };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError is not null) return validationError;
            var res = await service.GenerateReorderRequisitionLegacyAsync(normalized, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Warehouse_GenerateReorderRequisitionD01199");
    }
}
