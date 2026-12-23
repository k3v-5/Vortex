using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.FleetMaster.Services;

namespace Vortex.Api.Endpoints.Fleet;

public static partial class FleetUnitsEndpoints
{
    public static void MapSubLotD01133CancellationAndEcmLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/trips/cancellations", async (
            int companyId,
            int? unitId,
            int? operatorId,
            DateTime? startDate,
            DateTime? endDate,
            string? cancellationReasonCode,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var req = new TripCancellationAuditFilterRequest(companyId, unitId, operatorId, startDate, endDate, cancellationReasonCode);
            var result = await service.GetTripCancellationAuditLogsAsync(req, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).RequireAuthorization();

        group.MapPost("/trips/cancellations", async (
            CancelTripWithAuditRequest request,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var result = await service.CancelTripWithAuditAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).RequireAuthorization();

        group.MapGet("/units/ecm-downloads", async (
            int companyId,
            int? unitId,
            DateTime? startDate,
            DateTime? endDate,
            string? status,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var req = new EcmDownloadLogFilterRequest(companyId, unitId, startDate, endDate, status);
            var result = await service.GetEcmDownloadLogsAsync(req, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).RequireAuthorization();

        group.MapPost("/units/ecm-downloads", async (
            RegisterEcmEngineDownloadRecordRequest request,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var result = await service.RegisterEcmDownloadAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).RequireAuthorization();
    }
}
