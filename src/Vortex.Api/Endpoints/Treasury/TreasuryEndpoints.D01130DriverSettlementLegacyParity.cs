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
    private static void MapD01130DriverSettlementLegacyParity(RouteGroupBuilder group)
    {
        // ==========================================
        // L666: brwAutorizarLiquidacion.aspx
        // ==========================================
        group.MapGet("/driver-settlements/authorizations/search", async (
            [AsParameters] DriverSettlementFilterDto filter,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var result = await service.GetDriverSettlementsForAuthorizationAsync(filter, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("Treasury_SearchDriverSettlementsForAuthorization")
        .RequireAuthorization();

        group.MapPost("/driver-settlements/authorizations/batch-authorize", async (
            [FromBody] AuthorizeDriverSettlementBatchRequest request,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var result = await service.AuthorizeDriverSettlementBatchAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("Treasury_BatchAuthorizeDriverSettlements")
        .RequireAuthorization();
    }
}
