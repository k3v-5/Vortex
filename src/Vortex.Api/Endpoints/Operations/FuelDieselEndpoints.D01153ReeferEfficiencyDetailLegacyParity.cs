using System;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.FuelDiesel.Services;

namespace Vortex.Api.Endpoints.Operations;

public static partial class FuelDieselEndpoints
{
    private static void MapD01153ReeferEfficiencyDetailLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/reefer-efficiency-detail", async (
            [FromQuery] int companyId,
            [FromQuery] string? reeferEquipmentCode,
            [FromQuery] string? trailerEconomicNumber,
            [FromQuery] string? operatorName,
            [FromQuery] string? efficiencyStatus,
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            IFuelDieselService service,
            CancellationToken ct) =>
        {
            var result = await service.QueryReeferEfficiencyDetailReportLegacyAsync(
                companyId, reeferEquipmentCode, trailerEconomicNumber, operatorName,
                efficiencyStatus, startDateUtc, endDateUtc, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("FuelDiesel_QueryReeferEfficiencyDetailLegacy");
    }
}
