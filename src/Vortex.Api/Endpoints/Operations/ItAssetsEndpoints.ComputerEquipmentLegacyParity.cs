using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.ItAssets.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static class ItAssetsEndpointsComputerEquipmentLegacyParity
{
    public static RouteGroupBuilder MapItAssetsComputerEquipmentLegacyEndpoints(this RouteGroupBuilder group)
    {
        group.MapPost("/computers/legacy", async (
            [FromBody] SaveComputerAssetLegacyRequest request,
            IItAssetsService service,
            CancellationToken ct) =>
        {
            var result = await service.SaveComputerAssetLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ItAssets_SaveComputerAssetLegacy");

        group.MapDelete("/computers/{id:int}/legacy", async (
            int id,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            IItAssetsService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.DeleteComputerAssetLegacyAsync(cid, id, user ?? "SYSTEM", ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("ItAssets_DeleteComputerAssetLegacy");

        group.MapPost("/accessories/legacy", async (
            [FromBody] SaveComputerAccessoryLegacyRequest request,
            IItAssetsService service,
            CancellationToken ct) =>
        {
            var result = await service.SaveComputerAccessoryLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ItAssets_SaveComputerAccessoryLegacy");

        group.MapDelete("/accessories/{id:int}/legacy", async (
            int id,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            IItAssetsService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.DeleteComputerAccessoryLegacyAsync(cid, id, user ?? "SYSTEM", ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("ItAssets_DeleteComputerAccessoryLegacy");

        return group;
    }
}
