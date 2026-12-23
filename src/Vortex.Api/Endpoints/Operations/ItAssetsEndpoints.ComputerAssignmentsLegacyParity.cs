using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.ItAssets.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static class ItAssetsEndpointsComputerAssignmentsLegacyParity
{
    public static RouteGroupBuilder MapItAssetsComputerAssignmentsLegacyEndpoints(this RouteGroupBuilder group)
    {
        group.MapPost("/assignments/legacy", async (
            [FromBody] SaveComputerAssignmentLegacyRequest request,
            IItAssetsService service,
            CancellationToken ct) =>
        {
            var result = await service.SaveComputerAssignmentLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ItAssets_SaveComputerAssignmentLegacy");

        group.MapDelete("/assignments/{id:int}/legacy", async (
            int id,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            IItAssetsService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.DeleteComputerAssignmentLegacyAsync(cid, id, user ?? "SYSTEM", ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("ItAssets_DeleteComputerAssignmentLegacy");

        group.MapGet("/assignments/{id:int}/legacy", async (
            int id,
            [FromQuery] int? companyId,
            ITenantContext tenantContext,
            IItAssetsService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetComputerAssignmentByIdLegacyAsync(cid, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ItAssets_GetComputerAssignmentByIdLegacy");

        group.MapGet("/assignments/legacy", async (
            [FromQuery] int? companyId,
            ITenantContext tenantContext,
            IItAssetsService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetComputerAssignmentsLegacyAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ItAssets_GetComputerAssignmentsLegacy");

        return group;
    }
}
