using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Payroll;

namespace Vortex.Api.Endpoints.Payroll;

public static partial class PayrollEndpoints
{
    private static void MapD01130PrePayrollLegacyParity(RouteGroupBuilder group)
    {
        // ==========================================
        // L667: brwAutorizarPrenomina.aspx
        // ==========================================
        group.MapGet("/pre-payroll/authorizations/details", async (
            [AsParameters] PrePayrollFilterDto filter,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var result = await service.GetPrePayrollDetailsAsync(filter, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("Payroll_GetPrePayrollDetails")
        .RequireAuthorization();

        group.MapGet("/pre-payroll/authorizations/summary", async (
            [AsParameters] PrePayrollFilterDto filter,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var result = await service.GetPrePayrollSummaryAsync(filter, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("Payroll_GetPrePayrollSummary")
        .RequireAuthorization();

        group.MapPost("/pre-payroll/authorizations/batch-authorize", async (
            [FromBody] AuthorizePrePayrollBatchRequest request,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var result = await service.AuthorizePrePayrollBatchAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("Payroll_BatchAuthorizePrePayroll")
        .RequireAuthorization();

        group.MapPost("/pre-payroll/authorizations/batch-cancel", async (
            [FromBody] CancelPrePayrollBatchRequest request,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var result = await service.CancelPrePayrollBatchAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("Payroll_BatchCancelPrePayroll")
        .RequireAuthorization();

        group.MapPost("/pre-payroll/authorizations/recalculate", async (
            [FromBody] RecalculatePrePayrollAmountsRequest request,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var result = await service.RecalculatePrePayrollAmountsAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("Payroll_RecalculatePrePayrollAmounts")
        .RequireAuthorization();
    }
}
