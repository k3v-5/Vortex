using System;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Workshop;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Workshop;

public static partial class WorkshopManagementEndpoints
{
    private static void MapD01123DollyAndTireWarehouseLegacyParity(RouteGroupBuilder workshopGroup)
    {
        workshopGroup.MapGet("/legacy/dolly-maintenance-alerts", async (
            [FromQuery] int? companyId,
            [FromQuery] string? dollyNumber,
            [FromQuery] string? operationalStatus,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IWorkshopService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var res = await service.ListDollyMaintenanceAlertsLegacyAsync(cid, dollyNumber, operationalStatus, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Workshop_D01123_ListDollyMaintenanceAlerts");

        workshopGroup.MapPost("/legacy/dolly-maintenance-alerts/{alertId:int}/resolve", async (
            int alertId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            [FromBody] ResolveDollyMaintenanceAlertRequest request,
            IValidator<ResolveDollyMaintenanceAlertRequest> validator,
            ITenantContext tenantContext,
            IWorkshopService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            var normalized = request with { CompanyId = cid };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError is not null) return validationError;

            var actor = EndpointTenantResolver.ResolveActor(request.User, tenantContext);
            var res = await service.ResolveDollyMaintenanceAlertLegacyAsync(cid, alertId, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Workshop_D01123_ResolveDollyMaintenanceAlert");

        workshopGroup.MapGet("/legacy/tire-warehouse/warehouses", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IWorkshopService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var res = await service.ListTireWarehousesLegacyAsync(cid, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Workshop_D01123_ListTireWarehouses");

        workshopGroup.MapGet("/legacy/tire-warehouse", async (
            [FromQuery] int? companyId,
            [FromQuery] int? warehouseId,
            [FromQuery] string? subWarehouse,
            [FromQuery] int? tireRecordId,
            [FromQuery] string? code,
            [FromQuery] string? dot,
            [FromQuery] string? name,
            [FromQuery] string? brand,
            [FromQuery] string? supplier,
            [FromQuery] string? unitEconomicNumber,
            [FromQuery] DateTime? startDate,
            [FromQuery] DateTime? endDate,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IWorkshopService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var filter = new TireWarehouseStockFilterRequest(
                cid, warehouseId, subWarehouse, tireRecordId, code, dot, name, brand, supplier, unitEconomicNumber, startDate, endDate);

            var res = await service.ListTireWarehouseStockLegacyAsync(filter, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Workshop_D01123_ListTireWarehouseStock");
    }
}
