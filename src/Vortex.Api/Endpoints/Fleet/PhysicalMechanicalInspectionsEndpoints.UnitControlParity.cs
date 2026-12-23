using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.PhysicalInspection;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Fleet;

public static partial class PhysicalMechanicalInspectionsEndpoints
{
    private static void MapUnitControlParityEndpoints(RouteGroupBuilder group)
    {
        group.MapGet("/unit-control/tire-catalogs", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPhysicalInspectionService service,
            CancellationToken ct) =>
        {
            var cid = ResolveUnitControlCid(companyId, companyIdHeader, tenantContext);
            var result = await service.GetUnitControlTireCatalogsLegacyAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("PhysicalInspection_GetUnitControlTireCatalogs");

        group.MapGet("/unit-control/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPhysicalInspectionService service,
            CancellationToken ct) =>
        {
            var cid = ResolveUnitControlCid(companyId, companyIdHeader, tenantContext);
            var result = await service.GetUnitControlInspectionByIdLegacyAsync(cid, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("PhysicalInspection_GetUnitControlById");

        group.MapPost("/unit-control", async (
            [FromBody] SaveUnitControlInspectionLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPhysicalInspectionService service,
            CancellationToken ct) =>
        {
            var cid = ResolveUnitControlCid(request.CompanyId ?? companyId, companyIdHeader, tenantContext);
            var result = await service.SaveUnitControlInspectionLegacyAsync(cid, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("PhysicalInspection_SaveUnitControl");
    }

    private static int ResolveUnitControlCid(int? companyId, int? companyIdHeader, ITenantContext tenantContext) =>
        companyId is > 0 ? companyId.Value
        : (companyIdHeader is > 0 ? companyIdHeader.Value
        : (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 0));
}
