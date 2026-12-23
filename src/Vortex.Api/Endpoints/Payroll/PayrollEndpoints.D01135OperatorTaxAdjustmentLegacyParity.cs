// —————————————————————————————————————————————————————————————————————————————
// <copyright file="PayrollEndpoints.D01135OperatorTaxAdjustmentLegacyParity.cs" company="Vortex">
// Copyright (c) Vortex. All rights reserved.
// </copyright>
// —————————————————————————————————————————————————————————————————————————————

using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Payroll;

namespace Vortex.Api.Endpoints.Payroll;

public static partial class PayrollEndpoints
{
    private static void MapSubLotD01135OperatorTaxAdjustmentLegacyParity(RouteGroupBuilder group)
    {
        // L693: brwCambioImpuestosOperador.aspx
        group.MapGet("/operator-tax-rate-adjustments", async (
            [AsParameters] OperatorTaxAdjustmentFilterRequest request,
            IValidator<OperatorTaxAdjustmentFilterRequest> validator,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.ValidationProblem(val.ToDictionary());

            var result = await service.GetOperatorTaxRateAdjustmentsAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("Payroll_GetOperatorTaxRateAdjustments")
        .RequireAuthorization();

        group.MapPost("/operator-tax-rate-adjustments/authorize", async (
            [FromBody] AuthorizeOperatorTaxAdjustmentRequest request,
            IValidator<AuthorizeOperatorTaxAdjustmentRequest> validator,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.ValidationProblem(val.ToDictionary());

            var result = await service.AuthorizeOperatorTaxAdjustmentAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("Payroll_AuthorizeOperatorTaxAdjustment")
        .RequireAuthorization();

        group.MapPost("/operator-tax-rate-adjustments/remove", async (
            [FromBody] RemoveOperatorTaxAdjustmentRequest request,
            IValidator<RemoveOperatorTaxAdjustmentRequest> validator,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.ValidationProblem(val.ToDictionary());

            var result = await service.RemoveOperatorTaxAdjustmentAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("Payroll_RemoveOperatorTaxAdjustment")
        .RequireAuthorization();
    }
}
