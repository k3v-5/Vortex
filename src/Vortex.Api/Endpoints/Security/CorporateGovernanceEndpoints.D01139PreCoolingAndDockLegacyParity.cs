using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Governance.Services;

namespace Vortex.Api.Endpoints.Security;

public static partial class CorporateGovernanceEndpoints
{
    private static void MapD01139PreCoolingAndDockLegacyParity(RouteGroupBuilder group)
    {
        // L717: brwcertificadospreenfriado.aspx
        group.MapGet("/yard-pre-cooling-certificates", async (
            [FromQuery] int companyId,
            [FromQuery] string? filter,
            [FromQuery] bool? isInspectionApproved,
            [FromQuery] string? inspectionYardLocation,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var result = await service.GetYardPreCoolingCertificatesAsync(
                companyId, filter, isInspectionApproved, inspectionYardLocation, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("CorporateGovernance_GetYardPreCoolingCertificates")
        .RequireAuthorization();

        group.MapPost("/yard-pre-cooling-certificates", async (
            [FromBody] SaveYardPreCoolingCertificateLegacyRequest request,
            IValidator<SaveYardPreCoolingCertificateLegacyRequest> validator,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.ValidationProblem(val.ToDictionary());

            var result = await service.SaveYardPreCoolingCertificateAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("CorporateGovernance_SaveYardPreCoolingCertificate")
        .RequireAuthorization();

        // L721: brwcitasmuelledock.aspx
        group.MapGet("/yard-dock-appointments", async (
            [FromQuery] int companyId,
            [FromQuery] string? filter,
            [FromQuery] string? status,
            [FromQuery] string? appointmentType,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var result = await service.GetYardDockAppointmentsAsync(companyId, filter, status, appointmentType, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("CorporateGovernance_GetYardDockAppointments")
        .RequireAuthorization();

        group.MapPost("/yard-dock-appointments", async (
            [FromBody] SaveYardDockAppointmentLegacyRequest request,
            IValidator<SaveYardDockAppointmentLegacyRequest> validator,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.ValidationProblem(val.ToDictionary());

            var result = await service.SaveYardDockAppointmentAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("CorporateGovernance_SaveYardDockAppointment")
        .RequireAuthorization();

        group.MapPost("/yard-dock-appointments/status", async (
            [FromBody] UpdateYardDockAppointmentStatusLegacyRequest request,
            IValidator<UpdateYardDockAppointmentStatusLegacyRequest> validator,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.ValidationProblem(val.ToDictionary());

            var result = await service.UpdateYardDockAppointmentStatusAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("CorporateGovernance_UpdateYardDockAppointmentStatus")
        .RequireAuthorization();
    }
}
