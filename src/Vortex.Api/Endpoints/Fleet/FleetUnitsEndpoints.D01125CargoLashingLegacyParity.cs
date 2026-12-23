using System.Security.Claims;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.FleetMaster.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Fleet;

public static partial class FleetUnitsEndpoints
{
    public static void MapD01125CargoLashingLegacyParity(RouteGroupBuilder fleetUnitsGroup)
    {
        fleetUnitsGroup.MapGet("/cargo-lashing", async (
            [FromQuery] int? companyId,
            [FromQuery] bool? sinAmarre,
            [FromQuery] string? bitacora,
            [FromQuery] string? origen,
            [FromQuery] string? unidad,
            [FromQuery] DateTime? fechaIn,
            [FromQuery] DateTime? fechaFin,
            [FromQuery] int? idTrabajador,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? headerCompanyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var filter = new CargoLashingAssignmentFilterDto(
                CompanyId: cid,
                SinAmarre: sinAmarre,
                Bitacora: bitacora,
                Origen: origen,
                Unidad: unidad,
                FechaIn: fechaIn,
                FechaFin: fechaFin,
                IdTrabajador: idTrabajador
            );

            var result = await service.GetCargoLashingAssignmentsAsync(filter, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetUnits_GetCargoLashingAssignments").RequireAuthorization();

        fleetUnitsGroup.MapPost("/cargo-lashing", async (
            [FromBody] SaveCargoLashingAssignmentRequest request,
            IValidator<SaveCargoLashingAssignmentRequest> validator,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ClaimsPrincipal user,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
            {
                return Results.BadRequest(new { errors = validation.Errors });
            }

            var cid = request.CompanyId > 0 ? request.CompanyId : (headerCompanyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1));
            var username = user.Identity?.Name ?? tenantContext.CurrentUser;

            var result = await service.SaveCargoLashingAssignmentAsync(request with { CompanyId = cid }, username, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetUnits_SaveCargoLashingAssignment").RequireAuthorization();

        fleetUnitsGroup.MapDelete("/cargo-lashing/{assignmentOrderId:int}/{workerId:int}", async (
            int assignmentOrderId,
            int workerId,
            ClaimsPrincipal user,
            ITenantContext tenantContext,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var username = user.Identity?.Name ?? tenantContext.CurrentUser;
            var result = await service.DeleteCargoLashingAssignmentAsync(assignmentOrderId, workerId, username, ct);
            return result.IsSuccess ? Results.Ok(new { success = true }) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetUnits_DeleteCargoLashingAssignment").RequireAuthorization();
    }
}
