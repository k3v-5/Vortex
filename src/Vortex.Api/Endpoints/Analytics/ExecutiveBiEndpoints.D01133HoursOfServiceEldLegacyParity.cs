using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;

namespace Vortex.Api.Endpoints.Analytics;

public static partial class ExecutiveBiEndpoints
{
    public static void MapSubLotD01133HoursOfServiceEldLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/hours-of-service/eld", async (
            int companyId,
            int? operatorId,
            int? unitId,
            DateTime? startDate,
            DateTime? endDate,
            string? dutyStatus,
            bool? hasViolation,
            IExecutiveBiService service,
            CancellationToken ct) =>
        {
            var req = new EldHoursOfServiceFilterRequest(companyId, operatorId, unitId, startDate, endDate, dutyStatus, hasViolation);
            var result = await service.GetEldHoursOfServiceLogsAsync(req, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).RequireAuthorization();

        group.MapPost("/hours-of-service/eld", async (
            RegisterEldDutyEventRequest request,
            IExecutiveBiService service,
            CancellationToken ct) =>
        {
            var result = await service.RegisterEldDutyEventAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).RequireAuthorization();
    }
}
