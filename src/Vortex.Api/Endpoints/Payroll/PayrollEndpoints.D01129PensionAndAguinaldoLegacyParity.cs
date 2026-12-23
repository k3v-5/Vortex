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
    private static void MapD01129PensionAndAguinaldoEndpoints(RouteGroupBuilder group)
    {
        // ==========================================
        // 1. Pension Alimony (brwAutorizaPension.aspx / L656)
        // ==========================================
        group.MapGet("/pension-alimony/search", async (
            [AsParameters] PensionAlimonySearchRequest request,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var result = await service.SearchPensionAlimonyRecordsAsync(request, ct);
            return Results.Ok(result);
        })
        .WithName("Payroll_SearchPensionAlimony")
        .RequireAuthorization();

        group.MapGet("/pension-alimony/summary", async (
            [FromQuery] int? companyId,
            [FromQuery] int? periodId,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var result = await service.GetPensionAlimonySummaryAsync(companyId, periodId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("Payroll_GetPensionAlimonySummary")
        .RequireAuthorization();

        group.MapPost("/pension-alimony/authorize", async (
            [FromBody] AuthorizePensionAlimonyRequest request,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var result = await service.AuthorizePensionAlimonyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(new { authorizedCount = result.Value }) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("Payroll_AuthorizePensionAlimony")
        .RequireAuthorization();

        group.MapPost("/pension-alimony/cancel", async (
            [FromBody] CancelPensionAlimonyRequest request,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var result = await service.CancelPensionAlimonyAuthorizationAsync(request, ct);
            return result.IsSuccess ? Results.Ok(new { canceledCount = result.Value }) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("Payroll_CancelPensionAlimony")
        .RequireAuthorization();

        // ==========================================
        // 2. Christmas Bonus (brwAutorizarAguinaldo.aspx / L657)
        // ==========================================
        group.MapGet("/christmas-bonus/search", async (
            [AsParameters] ChristmasBonusSearchRequest request,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var result = await service.SearchChristmasBonusRecordsAsync(request, ct);
            return Results.Ok(result);
        })
        .WithName("Payroll_SearchChristmasBonus")
        .RequireAuthorization();

        group.MapGet("/christmas-bonus/summary", async (
            [FromQuery] int? companyId,
            [FromQuery] int? periodId,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var result = await service.GetChristmasBonusSummaryAsync(companyId, periodId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("Payroll_GetChristmasBonusSummary")
        .RequireAuthorization();

        group.MapPost("/christmas-bonus/authorize", async (
            [FromBody] AuthorizeChristmasBonusRequest request,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var result = await service.AuthorizeChristmasBonusAsync(request, ct);
            return result.IsSuccess ? Results.Ok(new { authorizedCount = result.Value }) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("Payroll_AuthorizeChristmasBonus")
        .RequireAuthorization();

        group.MapPost("/christmas-bonus/cancel", async (
            [FromBody] CancelChristmasBonusRequest request,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var result = await service.CancelChristmasBonusAuthorizationAsync(request, ct);
            return result.IsSuccess ? Results.Ok(new { canceledCount = result.Value }) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("Payroll_CancelChristmasBonus")
        .RequireAuthorization();
    }
}
