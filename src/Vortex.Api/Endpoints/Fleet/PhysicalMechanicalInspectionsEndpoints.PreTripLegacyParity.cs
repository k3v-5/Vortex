using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.PhysicalInspection;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Fleet;

public static partial class PhysicalMechanicalInspectionsEndpoints
{
    private static void MapPreTripLegacyParityEndpoints(RouteGroupBuilder group)
    {
        group.MapGet("/pre-trips/legacy/format-activities", async (
            [FromQuery] int? formatNumber,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPhysicalInspectionService service,
            CancellationToken ct) =>
        {
            var cid = ResolveUnitControlCid(companyId, companyIdHeader, tenantContext);
            var res = await service.GetPreTripFormatActivitiesLegacyAsync(cid, formatNumber ?? 3, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("PhysicalInspection_GetLegacyPreTripFormatActivities");

        group.MapGet("/pre-trips/legacy", async (
            [FromQuery] int? unitId,
            [FromQuery] string? search,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPhysicalInspectionService service,
            CancellationToken ct) =>
        {
            var cid = ResolveUnitControlCid(companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.ListPreTripInspectionsLegacyAsync(cid, unitId, search, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("PhysicalInspection_ListLegacyPreTrips");

        group.MapGet("/pre-trips/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPhysicalInspectionService service,
            CancellationToken ct) =>
        {
            var cid = ResolveUnitControlCid(companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetPreTripInspectionLegacyByIdAsync(cid, id, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.NotFound(new { error = res.Error });
        }).WithName("PhysicalInspection_GetLegacyPreTripById");

        group.MapPost("/pre-trips/legacy", async (
            [FromBody] SavePreTripInspectionLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPhysicalInspectionService service,
            CancellationToken ct) =>
        {
            var cid = ResolveUnitControlCid(request.CompanyId ?? companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = !string.IsNullOrWhiteSpace(request.User) ? request.User : (tenantContext.CurrentUser ?? "SYSTEM");
            var res = await service.SavePreTripInspectionLegacyAsync(cid, request, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("PhysicalInspection_SaveLegacyPreTrip");

        group.MapDelete("/pre-trips/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            IPhysicalInspectionService service,
            CancellationToken ct) =>
        {
            var cid = ResolveUnitControlCid(companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = !string.IsNullOrWhiteSpace(user) ? user : (tenantContext.CurrentUser ?? "SYSTEM");
            var res = await service.DeletePreTripInspectionLegacyAsync(cid, id, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("PhysicalInspection_DeleteLegacyPreTrip");
    }
}
