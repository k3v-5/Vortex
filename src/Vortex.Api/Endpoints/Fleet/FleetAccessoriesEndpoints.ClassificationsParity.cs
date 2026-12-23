using System.Linq;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Fleet;

public static partial class FleetAccessoriesEndpoints
{
    private static void MapAccessoryClassificationsParity(RouteGroupBuilder fleetAccessoryGroup)
    {
        fleetAccessoryGroup.MapGet("/classifications", async (
            [FromQuery] long? companyId,
            [FromQuery] string? kind,
            ITenantContext tenantContext,
            IFleetAccessoryAndEquipmentService service,
            CancellationToken ct) =>
        {
            var list = await service.GetAccessoryClassificationsAsync(ResolveCompanyId(companyId, tenantContext), kind, ct);
            return Results.Ok(list);
        }).WithName("FleetAccessories_GetClassifications");

        fleetAccessoryGroup.MapGet("/classifications/{id:long}", async (
            long id,
            [FromQuery] long? companyId,
            ITenantContext tenantContext,
            IFleetAccessoryAndEquipmentService service,
            CancellationToken ct) =>
        {
            var result = await service.GetAccessoryClassificationByIdAsync(ResolveCompanyId(companyId, tenantContext), id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("FleetAccessories_GetClassificationById");

        fleetAccessoryGroup.MapPost("/classifications", async (
            [FromBody] SaveFleetAccessoryClassificationRequest request,
            [FromQuery] long? companyId,
            IValidator<SaveFleetAccessoryClassificationRequest> validator,
            ITenantContext tenantContext,
            IFleetAccessoryAndEquipmentService service,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var user = tenantContext.CurrentUser ?? request.User ?? "SYSTEM";
            var result = await service.SaveAccessoryClassificationAsync(ResolveCompanyId(companyId, tenantContext), request, user, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetAccessories_SaveClassification");

        fleetAccessoryGroup.MapDelete("/classifications/{id:long}", async (
            long id,
            [FromQuery] long? companyId,
            ITenantContext tenantContext,
            IFleetAccessoryAndEquipmentService service,
            CancellationToken ct) =>
        {
            var result = await service.DeleteAccessoryClassificationAsync(
                ResolveCompanyId(companyId, tenantContext),
                id,
                tenantContext.CurrentUser ?? "SYSTEM",
                ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetAccessories_DeleteClassification");
    }
}
