using System.Linq;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Workshop;

namespace Vortex.Api.Endpoints.Workshop;

public static partial class WorkshopManagementEndpoints
{
    private static void MapD01154PneumaticAirLeakDiagnosticLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/pneumatic-leak-diagnostics", async (
            [FromQuery] int companyId,
            [FromQuery] string? unitNumber,
            [FromQuery] string? severity,
            [FromQuery] string? status,
            IWorkshopService service,
            CancellationToken ct) =>
        {
            var result = await service.ListPneumaticAirLeakDiagnosticsLegacyAsync(companyId, unitNumber, severity, status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("Workshop_ListPneumaticAirLeakDiagnosticsLegacy");

        group.MapPost("/pneumatic-leak-diagnostics", async (
            [FromBody] UpsertPneumaticAirLeakDiagnosticLegacyRequest request,
            IValidator<UpsertPneumaticAirLeakDiagnosticLegacyRequest> validator,
            IWorkshopService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.UpsertPneumaticAirLeakDiagnosticLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("Workshop_UpsertPneumaticAirLeakDiagnosticLegacy");
    }
}
