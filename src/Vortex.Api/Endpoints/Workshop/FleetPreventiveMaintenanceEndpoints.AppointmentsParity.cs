using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.FleetPreventiveMaintenance;
using Vortex.Application.Features.FleetPreventiveMaintenance.Dtos;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Workshop;

public static partial class FleetPreventiveMaintenanceEndpoints
{
    private static void MapAppointmentsLegacyParity(RouteGroupBuilder mttoGroup)
    {
        mttoGroup.MapGet("/appointments/{id:int}", async (
            int id,
            int? companyId,
            IFleetPreventiveMaintenanceService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = companyId.HasValue && companyId.Value > 0 ? companyId.Value : tenantContext.CurrentCompanyId;
            var result = await service.GetWorkshopAppointmentByIdAsync(id, cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("FleetMtto_GetAppointmentById");

        mttoGroup.MapPut("/appointments/{id:int}/schedule", async (
            int id,
            [FromBody] UpdateWorkshopAppointmentScheduleRequest request,
            int? companyId,
            IValidator<UpdateWorkshopAppointmentScheduleRequest> validator,
            IFleetPreventiveMaintenanceService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = companyId.HasValue && companyId.Value > 0 ? companyId.Value : tenantContext.CurrentCompanyId;
            var effective = request with { Id = id > 0 ? id : request.Id, User = tenantContext.CurrentUser ?? request.User };
            var val = await validator.ValidateAsync(effective, ct);
            if (!val.IsValid) return Results.BadRequest(val.Errors);

            var result = await service.UpdateWorkshopAppointmentScheduleAsync(
                cid, effective, tenantContext.CurrentUser ?? "SYSTEM", ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetMtto_UpdateAppointmentSchedule");
    }
}
