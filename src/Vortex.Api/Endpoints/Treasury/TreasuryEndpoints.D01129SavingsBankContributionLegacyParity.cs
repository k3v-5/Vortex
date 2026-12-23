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
    private static void MapD01129SavingsBankContributionLegacyParity(RouteGroupBuilder group)
    {
        // ==========================================
        // 3. Savings Bank Contribution (brwAutorizarAportacionaCajadeAhorro.aspx / L658)
        // ==========================================
        group.MapGet("/savings-bank-contributions/search", async (
            [AsParameters] SavingsBankContributionSearchRequest request,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var result = await service.SearchSavingsBankContributionsAsync(request, ct);
            return Results.Ok(result);
        })
        .WithName("Treasury_SearchSavingsBankContributions")
        .RequireAuthorization();

        group.MapPost("/savings-bank-contributions/authorize", async (
            [FromBody] AuthorizeSavingsBankContributionRequest request,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var result = await service.AuthorizeSavingsBankContributionAsync(request, ct);
            return result.IsSuccess ? Results.Ok(new { success = true }) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("Treasury_AuthorizeSavingsBankContribution")
        .RequireAuthorization();

        group.MapPost("/savings-bank-contributions/reject", async (
            [FromBody] RejectSavingsBankContributionRequest request,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var result = await service.RejectSavingsBankContributionAsync(request, ct);
            return result.IsSuccess ? Results.Ok(new { success = true }) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("Treasury_RejectSavingsBankContribution")
        .RequireAuthorization();
    }
}
