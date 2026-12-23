using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.FleetPreventiveMaintenance;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Workshop;

public static partial class FleetPreventiveMaintenanceEndpoints
{
    private static void MapPreventiveCatalogLegacyParityEndpoints(RouteGroupBuilder mttoGroup)
    {
        mttoGroup.MapPost("/legacy/preventive-programs", async (
            [FromBody] SavePreventiveMaintenanceHeaderLegacyDto request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFleetPreventiveMaintenanceService service,
            CancellationToken ct) =>
        {
            var cid = request.CompanyId > 0 ? request.CompanyId : (companyId ?? companyIdHeader ?? tenantContext.CurrentCompanyId);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var actor = string.IsNullOrWhiteSpace(request.User) ? (tenantContext.CurrentUser ?? "SYSTEM") : request.User;
            var res = await service.SavePreventiveMaintenanceHeaderLegacyAsync(request with { CompanyId = cid, User = actor }, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("FleetMtto_SavePreventiveProgramLegacy");

        mttoGroup.MapGet("/legacy/preventive-programs/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFleetPreventiveMaintenanceService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? tenantContext.CurrentCompanyId;
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var res = await service.GetPreventiveMaintenanceHeaderByIdLegacyAsync(cid, id, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.NotFound(new { error = res.Error });
        }).WithName("FleetMtto_GetPreventiveProgramByIdLegacy");

        mttoGroup.MapDelete("/legacy/preventive-programs/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFleetPreventiveMaintenanceService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? tenantContext.CurrentCompanyId;
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var res = await service.DeletePreventiveMaintenanceHeaderLegacyAsync(cid, id, tenantContext.CurrentUser ?? "SYSTEM", ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("FleetMtto_DeletePreventiveProgramLegacy");

        mttoGroup.MapPost("/legacy/preventive-programs/details", async (
            [FromBody] SavePreventiveMaintenanceDetailLegacyDto request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFleetPreventiveMaintenanceService service,
            CancellationToken ct) =>
        {
            var cid = request.CompanyId > 0 ? request.CompanyId : (companyId ?? companyIdHeader ?? tenantContext.CurrentCompanyId);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var actor = string.IsNullOrWhiteSpace(request.User) ? (tenantContext.CurrentUser ?? "SYSTEM") : request.User;
            var res = await service.AddPreventiveMaintenanceDetailLegacyAsync(request with { CompanyId = cid, User = actor }, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("FleetMtto_AddPreventiveProgramDetailLegacy");

        mttoGroup.MapDelete("/legacy/preventive-programs/details/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFleetPreventiveMaintenanceService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? tenantContext.CurrentCompanyId;
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var res = await service.DeletePreventiveMaintenanceDetailLegacyAsync(cid, id, tenantContext.CurrentUser ?? "SYSTEM", ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("FleetMtto_DeletePreventiveProgramDetailLegacy");
    }
}
