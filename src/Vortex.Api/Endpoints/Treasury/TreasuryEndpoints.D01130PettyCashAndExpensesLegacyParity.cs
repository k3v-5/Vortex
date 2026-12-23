using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Treasury.Services;

namespace Vortex.Api.Endpoints.Treasury;

public static partial class TreasuryEndpoints
{
    private static void MapD01130PettyCashAndExpensesLegacyParity(RouteGroupBuilder group)
    {
        // ==========================================
        // L663: brwAutorizaReposicion.aspx
        // ==========================================
        group.MapGet("/petty-cash-replenishments/authorizations/search", async (
            [AsParameters] PettyCashReplenishmentFilterDto filter,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var result = await service.GetPettyCashReplenishmentsAsync(filter, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("Treasury_SearchPettyCashReplenishmentsForAuthorization")
        .RequireAuthorization();

        group.MapPost("/petty-cash-replenishments/authorizations/authorize", async (
            [FromBody] AuthorizePettyCashReplenishmentRequest request,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var result = await service.AuthorizePettyCashReplenishmentAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("Treasury_AuthorizePettyCashReplenishment")
        .RequireAuthorization();

        // ==========================================
        // L665: brwAutorizarGastoExtraordinario.aspx
        // ==========================================
        group.MapGet("/extraordinary-expenses/authorizations/search", async (
            [AsParameters] ExtraordinaryExpenseFilterDto filter,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var result = await service.GetExtraordinaryExpensesForApprovalAsync(filter, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("Treasury_SearchExtraordinaryExpensesForApproval")
        .RequireAuthorization();

        group.MapPost("/extraordinary-expenses/authorizations/batch-authorize", async (
            [FromBody] AuthorizeExtraordinaryExpenseBatchRequest request,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var result = await service.AuthorizeExtraordinaryExpenseBatchAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("Treasury_BatchAuthorizeExtraordinaryExpenses")
        .RequireAuthorization();

        group.MapPost("/extraordinary-expenses/authorizations/revert", async (
            [FromBody] RevertExtraordinaryExpenseRequest request,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var result = await service.RevertExtraordinaryExpenseToPendingAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("Treasury_RevertExtraordinaryExpense")
        .RequireAuthorization();
    }
}
