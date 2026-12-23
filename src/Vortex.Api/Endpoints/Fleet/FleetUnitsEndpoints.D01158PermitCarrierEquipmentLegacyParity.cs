using System.Linq;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.FleetMaster.Services;

namespace Vortex.Api.Endpoints.Fleet;

public static partial class FleetUnitsEndpoints
{
    private static void MapD01158PermitCarrierEquipmentLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/permit-carrier-equipment", async (
            [FromQuery] int companyId,
            [FromQuery] string? filter,
            [FromQuery] string? status,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var result = await service.ListPermitCarrierEquipmentRosterLegacyAsync(companyId, filter, status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("Fleet_ListPermitCarrierEquipmentRosterLegacy");

        group.MapPost("/permit-carrier-equipment", async (
            [FromBody] UpsertPermitCarrierEquipmentLegacyRequest request,
            IValidator<UpsertPermitCarrierEquipmentLegacyRequest> validator,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.UpsertPermitCarrierEquipmentLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("Fleet_UpsertPermitCarrierEquipmentLegacy");
    }
}
