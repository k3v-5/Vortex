using System.Linq;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.TireLifecycle.Dtos;
using Vortex.Application.Features.TireLifecycle.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Fleet;

public static partial class TireLifecycleEndpoints
{
    private static void MapDamageClassificationsLegacyParity(RouteGroupBuilder tireLifecyclePhase193Group)
    {
        tireLifecyclePhase193Group.MapGet("/damages/{id:int}", async (
            int id,
            ITireLifecycleService service,
            CancellationToken ct) =>
        {
            var result = await service.GetDamageTypeByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("TireLifecyclePhase193_GetDamageById");

        tireLifecyclePhase193Group.MapPost("/damages/legacy-save", async (
            [FromBody] SaveLegacyTireDamageClassificationRequest request,
            IValidator<SaveLegacyTireDamageClassificationRequest> validator,
            ITenantContext tenantContext,
            ITireLifecycleService service,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var user = tenantContext.CurrentUser ?? request.User ?? "SYSTEM";
            var result = await service.SaveLegacyDamageTypeAsync(request, user, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TireLifecyclePhase193_SaveLegacyDamage");

        tireLifecyclePhase193Group.MapDelete("/damages/{id:int}/legacy-delete", async (
            int id,
            ITenantContext tenantContext,
            ITireLifecycleService service,
            CancellationToken ct) =>
        {
            var result = await service.DeleteLegacyDamageTypeAsync(id, tenantContext.CurrentUser ?? "SYSTEM", ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("TireLifecyclePhase193_DeleteLegacyDamage");
    }
}
