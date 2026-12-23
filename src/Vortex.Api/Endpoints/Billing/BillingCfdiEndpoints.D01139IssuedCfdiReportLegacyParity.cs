using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;

namespace Vortex.Api.Endpoints.Billing;

public static partial class BillingCfdiEndpoints
{
    private static void MapSubLotD01139IssuedCfdiReportLegacyParity(RouteGroupBuilder group)
    {
        // L718: brwCFDIEmitidos.aspx
        group.MapGet("/issued-cfdi-counters", async (
            [AsParameters] IssuedCfdiCounterReportFilterLegacyRequest filter,
            IBillingAndCfdiService service,
            CancellationToken ct) =>
        {
            var result = await service.GetIssuedCfdiCounterReportAsync(filter, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("BillingCfdi_GetIssuedCfdiCounterReport")
        .RequireAuthorization();
    }
}
