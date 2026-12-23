using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Workshop;

public static partial class WorkshopExternalServicesEndpoints
{
    private static void MapTaskActionSuppliesLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/tasks/legacy/action-supplies/{taskId:int}", async (
            int taskId,
            [FromQuery] int? actionTaskId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IWorkshopExternalServicesService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictSupplyCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetMaintenanceTaskActionSupplyHeaderLegacyAsync(cid, taskId, actionTaskId, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.NotFound(new { error = res.Error });
        }).WithName("WorkshopExternal_GetLegacyTaskActionSupplyHeader");

        group.MapGet("/tasks/legacy/action-supplies/{taskId:int}/items", async (
            int taskId,
            [FromQuery] int? actionTaskId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IWorkshopExternalServicesService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictSupplyCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.ListMaintenanceTaskActionSuppliesLegacyAsync(cid, taskId, actionTaskId, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("WorkshopExternal_ListLegacyTaskActionSupplies");

        group.MapPost("/tasks/legacy/action-supplies", async (
            [FromBody] SaveMaintenanceTaskActionSupplyLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IWorkshopExternalServicesService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictSupplyCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = !string.IsNullOrWhiteSpace(request.User) ? request.User : (tenantContext.CurrentUser ?? "SYSTEM");
            var res = await service.SaveMaintenanceTaskActionSupplyLegacyAsync(cid, request, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("WorkshopExternal_SaveLegacyTaskActionSupply");

        group.MapDelete("/tasks/legacy/action-supplies/{supplyId:int}", async (
            int supplyId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            IWorkshopExternalServicesService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictSupplyCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = !string.IsNullOrWhiteSpace(user) ? user : (tenantContext.CurrentUser ?? "SYSTEM");
            var res = await service.CancelMaintenanceTaskActionSupplyLegacyAsync(cid, supplyId, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("WorkshopExternal_CancelLegacyTaskActionSupply");
    }
}
