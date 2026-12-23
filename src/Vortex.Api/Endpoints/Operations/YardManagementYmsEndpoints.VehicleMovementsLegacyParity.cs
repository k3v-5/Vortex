using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.YardOperationsYms.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static partial class YardManagementYmsEndpoints
{
    private static void MapVehicleMovementsParity(RouteGroupBuilder ymsGroup)
    {
        ymsGroup.MapPost("/vehicle-movements/legacy", async (
            [FromBody] SaveYardVehicleMovementLegacyRequest request,
            IYardOperationsYmsService service,
            CancellationToken ct) =>
        {
            var result = await service.SaveYardVehicleMovementLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("YardYms_SaveVehicleMovementLegacy");

        ymsGroup.MapDelete("/vehicle-movements/{id:int}/legacy", async (
            int id,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            IYardOperationsYmsService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.DeleteYardVehicleMovementLegacyAsync(cid, id, user ?? "SYSTEM", ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("YardYms_DeleteVehicleMovementLegacy");

        ymsGroup.MapGet("/vehicle-movements/{id:int}/legacy", async (
            int id,
            [FromQuery] int? companyId,
            ITenantContext tenantContext,
            IYardOperationsYmsService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetYardVehicleMovementByIdLegacyAsync(cid, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("YardYms_GetVehicleMovementByIdLegacy");

        ymsGroup.MapGet("/vehicle-movements/legacy", async (
            [FromQuery] int? companyId,
            ITenantContext tenantContext,
            IYardOperationsYmsService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetYardVehicleMovementsLegacyAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("YardYms_GetVehicleMovementsLegacy");
    }
}
