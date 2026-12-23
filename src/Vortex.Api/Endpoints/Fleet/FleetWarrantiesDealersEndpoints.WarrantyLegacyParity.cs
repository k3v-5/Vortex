using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.FleetWarrantiesAndDealers.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Fleet;

public static class FleetWarrantiesDealersEndpointsWarrantyParity
{
    public static void MapWarrantyLegacyParity(RouteGroupBuilder fleetWarrantiesGroup)
    {
        fleetWarrantiesGroup.MapGet("/warranties/product/legacy", async (
            [FromQuery] int? companyId,
            [FromQuery] int? unitId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFleetWarrantiesAndDealersService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetProductWarrantiesLegacyAsync(cid, unitId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetWarranties_GetProductWarrantiesLegacy");

        fleetWarrantiesGroup.MapPost("/warranties/product/legacy-save", async (
            [FromBody] SaveProductWarrantyLegacyRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFleetWarrantiesAndDealersService service,
            CancellationToken ct) =>
        {
            var cid = request.CompanyId > 0 ? request.CompanyId : ResolveCompanyId(null, companyIdHeader, tenantContext);
            var req = request with { CompanyId = cid };
            var result = await service.SaveProductWarrantyLegacyAsync(req, ct);
            return result.IsSuccess
                ? Results.Ok(new { message = result.Value.Message, data = result.Value.Data })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetWarranties_SaveProductWarrantyLegacy");

        fleetWarrantiesGroup.MapDelete("/warranties/product/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            IFleetWarrantiesAndDealersService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.DeleteProductWarrantyLegacyAsync(cid, id, user ?? "SYSTEM", ct);
            return result.IsSuccess
                ? Results.Ok(new { message = result.Value })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetWarranties_DeleteProductWarrantyLegacy");

        fleetWarrantiesGroup.MapGet("/warranties/maintenance/legacy", async (
            [FromQuery] int? companyId,
            [FromQuery] int? unitId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFleetWarrantiesAndDealersService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetMaintenanceWarrantiesLegacyAsync(cid, unitId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetWarranties_GetMaintenanceWarrantiesLegacy");

        fleetWarrantiesGroup.MapGet("/warranties/maintenance/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFleetWarrantiesAndDealersService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetMaintenanceWarrantyByIdLegacyAsync(cid, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("FleetWarranties_GetMaintenanceWarrantyByIdLegacy");

        fleetWarrantiesGroup.MapPost("/warranties/maintenance/legacy-save", async (
            [FromBody] SaveMaintenanceWarrantyLegacyRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFleetWarrantiesAndDealersService service,
            CancellationToken ct) =>
        {
            var cid = request.CompanyId > 0 ? request.CompanyId : ResolveCompanyId(null, companyIdHeader, tenantContext);
            var req = request with { CompanyId = cid };
            var result = await service.SaveMaintenanceWarrantyLegacyAsync(req, ct);
            return result.IsSuccess
                ? Results.Ok(new { message = result.Value.Message, data = result.Value.Data })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetWarranties_SaveMaintenanceWarrantyLegacy");

        fleetWarrantiesGroup.MapDelete("/warranties/maintenance/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            IFleetWarrantiesAndDealersService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.DeleteMaintenanceWarrantyLegacyAsync(cid, id, user ?? "SYSTEM", ct);
            return result.IsSuccess
                ? Results.Ok(new { message = result.Value })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetWarranties_DeleteMaintenanceWarrantyLegacy");

        fleetWarrantiesGroup.MapPost("/warranties/maintenance/legacy-part-save", async (
            [FromBody] SaveMaintenanceWarrantyPartLegacyRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFleetWarrantiesAndDealersService service,
            CancellationToken ct) =>
        {
            var cid = request.CompanyId > 0 ? request.CompanyId : ResolveCompanyId(null, companyIdHeader, tenantContext);
            var req = request with { CompanyId = cid };
            var result = await service.SaveMaintenanceWarrantyPartLegacyAsync(req, ct);
            return result.IsSuccess
                ? Results.Ok(new { message = result.Value.Message, data = result.Value.Data })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetWarranties_SaveMaintenanceWarrantyPartLegacy");

        fleetWarrantiesGroup.MapDelete("/warranties/maintenance/legacy-part/{detailId:int}", async (
            int detailId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            IFleetWarrantiesAndDealersService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.DeleteMaintenanceWarrantyPartLegacyAsync(cid, detailId, user ?? "SYSTEM", ct);
            return result.IsSuccess
                ? Results.Ok(new { message = result.Value })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetWarranties_DeleteMaintenanceWarrantyPartLegacy");

        fleetWarrantiesGroup.MapGet("/warranties/unit-alerts/legacy", async (
            [FromQuery] int? companyId,
            [FromQuery] int? unitId,
            [FromQuery] string? unitNumber,
            [FromQuery] int currentOdometerKm,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFleetWarrantiesAndDealersService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetUnitActiveWarrantiesLegacyAsync(cid, unitId, unitNumber, currentOdometerKm, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetWarranties_GetUnitActiveWarrantiesLegacy");
    }

    private static int ResolveCompanyId(int? companyId, int? companyIdHeader, ITenantContext ctx) =>
        companyId ?? companyIdHeader ?? (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
