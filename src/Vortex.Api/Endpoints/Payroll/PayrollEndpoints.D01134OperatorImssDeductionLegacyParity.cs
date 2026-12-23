// —————————————————————————————————————————————————————————————————————————————
// <copyright file="PayrollEndpoints.D01134OperatorImssDeductionLegacyParity.cs" company="Vortex">
// Copyright (c) Vortex. All rights reserved.
// </copyright>
// —————————————————————————————————————————————————————————————————————————————

using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Payroll;

namespace Vortex.Api.Endpoints.Payroll
{
    public static partial class PayrollEndpoints
    {
        private static void MapSubLotD01134OperatorImssDeductionLegacyParity(RouteGroupBuilder group)
        {
            // L691: brwCalculoDeduccionSeguroSocialAnualOperador.aspx
            group.MapPost("/operators/annual-imss-deductions/search", async (
                OperatorAnnualImssFilterRequest request,
                IPayrollService service,
                CancellationToken ct) =>
            {
                var result = await service.GetOperatorAnnualImssDeductionsAsync(request, ct);
                return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
            }).WithName("Payroll_GetOperatorAnnualImssDeductions").RequireAuthorization();

            group.MapPost("/operators/annual-imss-deductions/calculate", async (
                CalculateOperatorAnnualImssDeductionRequest request,
                IPayrollService service,
                CancellationToken ct) =>
            {
                var result = await service.CalculateOperatorAnnualImssDeductionAsync(request, ct);
                return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
            }).WithName("Payroll_CalculateOperatorAnnualImssDeduction").RequireAuthorization();

            group.MapPost("/operators/annual-imss-deductions/settle", async (
                ApplyOperatorAnnualImssSettlementRequest request,
                IPayrollService service,
                CancellationToken ct) =>
            {
                var result = await service.ApplyOperatorAnnualImssSettlementAsync(request, ct);
                return result.IsSuccess ? Results.Ok(new { success = result.Value }) : Results.BadRequest(new { error = result.Error });
            }).WithName("Payroll_ApplyOperatorAnnualImssSettlement").RequireAuthorization();
        }
    }
}
