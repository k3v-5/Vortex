using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.YardOperationsYms.Dtos;
using Vortex.Application.Features.YardOperationsYms.Services;

namespace Vortex.Api.Endpoints.Operations;

public static partial class YardManagementYmsEndpoints
{
    private static void MapPatioConfigParity(RouteGroupBuilder ymsGroup)
    {
        ymsGroup.MapGet("/patio-config/legacy/{id:int}", async (
            int id,
            int? companyId,
            IYardOperationsYmsService service,
            CancellationToken ct) =>
        {
            var result = await service.GetPatioLayoutConfigLegacyAsync(id, companyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("YardYms_GetPatioLayoutConfigLegacy");

        ymsGroup.MapPost("/patio-config/legacy-save", async (
            SavePatioLayoutConfigLegacyRequest request,
            IYardOperationsYmsService service,
            CancellationToken ct) =>
        {
            var result = await service.SavePatioLayoutConfigLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("YardYms_SavePatioLayoutConfigLegacy");

        ymsGroup.MapDelete("/patio-config/legacy/{id:int}", async (
            int id,
            int? companyId,
            string? user,
            IYardOperationsYmsService service,
            CancellationToken ct) =>
        {
            var result = await service.DeletePatioLayoutConfigLegacyAsync(id, companyId, user, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("YardYms_DeletePatioLayoutConfigLegacy");

        ymsGroup.MapPut("/patio-config/legacy/blocks/rename", async (
            RenamePatioBlockLegacyRequest request,
            IYardOperationsYmsService service,
            CancellationToken ct) =>
        {
            var result = await service.RenamePatioBlockLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("YardYms_RenamePatioBlockLegacy");

        ymsGroup.MapPut("/patio-config/legacy/stalls/rename", async (
            RenamePatioStallLegacyRequest request,
            IYardOperationsYmsService service,
            CancellationToken ct) =>
        {
            var result = await service.RenamePatioStallLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("YardYms_RenamePatioStallLegacy");
    }
}
