using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Fleet;

public static partial class AdvancedTiresEndpoints
{
    private static void MapConditionsParity(RouteGroupBuilder advancedTiresGroup)
    {
        advancedTiresGroup.MapGet("/catalogs/tire-conditions/legacy/{id:int}", async (
            int id,
            int? companyId,
            ITenantContext tenantContext,
            IAdvancedTireRfidService service,
            CancellationToken ct) =>
        {
            if (companyId.HasValue && companyId.Value > 0)
                tenantContext.SetTenant(companyId.Value);

            var result = await service.GetTireConditionByIdLegacyAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("AdvancedTires_GetTireConditionLegacyById");

        advancedTiresGroup.MapPost("/catalogs/tire-conditions/legacy-save", async (
            SaveTireConditionLegacyDto dto,
            int? companyId,
            ITenantContext tenantContext,
            IAdvancedTireRfidService service,
            CancellationToken ct) =>
        {
            if (companyId.HasValue && companyId.Value > 0)
                tenantContext.SetTenant(companyId.Value);

            var result = await service.SaveTireConditionLegacyAsync(dto, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("AdvancedTires_SaveTireConditionLegacy");

        advancedTiresGroup.MapDelete("/catalogs/tire-conditions/legacy/{id:int}", async (
            int id,
            string? user,
            int? companyId,
            ITenantContext tenantContext,
            IAdvancedTireRfidService service,
            CancellationToken ct) =>
        {
            if (companyId.HasValue && companyId.Value > 0)
                tenantContext.SetTenant(companyId.Value);

            var result = await service.DeleteTireConditionLegacyAsync(id, user ?? tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("AdvancedTires_DeleteTireConditionLegacy");
    }
}
