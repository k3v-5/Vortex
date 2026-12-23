using System.Linq;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.EquipmentChecklist.DTOs;
using Vortex.Application.Features.EquipmentChecklist.Services;
using Vortex.Application.Features.EquipmentChecklist.Validators;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Workshop;

public static partial class EquipmentChecklistsEndpoints
{
    private static void MapLegacyClassificationsParityEndpoints(RouteGroupBuilder group)
    {
        // Task Classifications (abcClasificacionTareas)
        group.MapGet("/task-classifications/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IEquipmentChecklistService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCid(companyId, companyIdHeader, tenantContext);
            var result = await service.GetLegacyTaskClassificationByIdAsync(cid, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("EquipmentChecklist_GetTaskClassificationById");

        group.MapPost("/task-classifications", async (
            [FromBody] SaveLegacyTaskClassificationRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IEquipmentChecklistService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCid(companyId, companyIdHeader, tenantContext);
            var validator = new SaveLegacyTaskClassificationRequestValidator();
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.SaveLegacyTaskClassificationAsync(cid, request, ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("EquipmentChecklist_SaveTaskClassification");

        group.MapDelete("/task-classifications/{id:int}", async (
            int id,
            [FromQuery] string? user,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IEquipmentChecklistService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCid(companyId, companyIdHeader, tenantContext);
            var result = await service.DeleteLegacyTaskClassificationAsync(cid, id, user, ct);
            return result.IsSuccess
                ? Results.Ok(new { message = result.Value })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("EquipmentChecklist_DeleteTaskClassification");

        // Preventative Classifications (abcClasificacionPreventivo)
        group.MapGet("/preventative-classifications/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IEquipmentChecklistService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCid(companyId, companyIdHeader, tenantContext);
            var result = await service.GetLegacyPreventativeClassificationByIdAsync(cid, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("EquipmentChecklist_GetPreventativeClassificationById");

        group.MapPost("/preventative-classifications", async (
            [FromBody] SaveLegacyPreventativeClassificationRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IEquipmentChecklistService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCid(companyId, companyIdHeader, tenantContext);
            var validator = new SaveLegacyPreventativeClassificationRequestValidator();
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.SaveLegacyPreventativeClassificationAsync(cid, request, ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("EquipmentChecklist_SavePreventativeClassification");

        group.MapDelete("/preventative-classifications/{id:int}", async (
            int id,
            [FromQuery] string? user,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IEquipmentChecklistService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCid(companyId, companyIdHeader, tenantContext);
            var result = await service.DeleteLegacyPreventativeClassificationAsync(cid, id, user, ct);
            return result.IsSuccess
                ? Results.Ok(new { message = result.Value })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("EquipmentChecklist_DeletePreventativeClassification");
    }
}
