using System.Linq;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;

namespace Vortex.Api.Endpoints.Payroll;

public static class EmployeeUniformsEndpointsD01156OperatorEndowmentsParity
{
    public static void MapOperatorEndowmentsParity(RouteGroupBuilder group)
    {
        group.MapGet("/operator-endowments", async (
            [FromQuery] int companyId,
            [FromQuery] string? operatorEmployeeNumber,
            [FromQuery] string? operatorName,
            [FromQuery] string? status,
            IEmployeeUniformService service,
            CancellationToken ct) =>
        {
            var result = await service.QueryOperatorUniformEndowmentsLegacyAsync(
                companyId, operatorEmployeeNumber, operatorName, status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("Uniform_QueryOperatorEndowmentsLegacy");

        group.MapPost("/operator-endowments", async (
            [FromBody] UpsertOperatorUniformEndowmentLegacyRequest request,
            IValidator<UpsertOperatorUniformEndowmentLegacyRequest> validator,
            IEmployeeUniformService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.UpsertOperatorUniformEndowmentLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("Uniform_UpsertOperatorEndowmentLegacy");
    }
}
