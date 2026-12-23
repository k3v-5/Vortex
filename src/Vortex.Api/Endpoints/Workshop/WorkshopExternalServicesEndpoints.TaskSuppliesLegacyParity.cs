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
    private static void MapTaskSuppliesLegacyParity(RouteGroupBuilder workshopExternalServicesGroup)
    {
        workshopExternalServicesGroup.MapGet("/tasks/legacy/{taskId:int}", async (
            int taskId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IWorkshopExternalServicesService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictSupplyCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetMaintenanceTaskSupplyHeaderLegacyAsync(cid, taskId, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.NotFound(new { error = res.Error });
        }).WithName("WorkshopExternal_GetLegacyTaskSupplyHeader");

        workshopExternalServicesGroup.MapGet("/tasks/legacy/{taskId:int}/supplies", async (
            int taskId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IWorkshopExternalServicesService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictSupplyCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.ListMaintenanceTaskSuppliesLegacyAsync(cid, taskId, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("WorkshopExternal_ListLegacyTaskSupplies");

        workshopExternalServicesGroup.MapPost("/tasks/legacy/supplies", async (
            [FromBody] SaveMaintenanceTaskSupplyLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IWorkshopExternalServicesService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictSupplyCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = !string.IsNullOrWhiteSpace(request.User) ? request.User : (tenantContext.CurrentUser ?? "SYSTEM");
            var res = await service.SaveMaintenanceTaskSupplyLegacyAsync(cid, request, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("WorkshopExternal_SaveLegacyTaskSupply");

        workshopExternalServicesGroup.MapDelete("/tasks/legacy/supplies/{supplyId:int}", async (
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
            var res = await service.CancelMaintenanceTaskSupplyLegacyAsync(cid, supplyId, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("WorkshopExternal_CancelLegacyTaskSupply");
    }

    private static int ResolveStrictSupplyCompanyId(
        int? queryCompanyId, int? headerCompanyId, int? bodyCompanyId, ITenantContext ctx)
    {
        if (queryCompanyId.HasValue && queryCompanyId.Value > 0) return queryCompanyId.Value;
        if (headerCompanyId.HasValue && headerCompanyId.Value > 0) return headerCompanyId.Value;
        if (bodyCompanyId.HasValue && bodyCompanyId.Value > 0) return bodyCompanyId.Value;
        return ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 0;
    }
}
