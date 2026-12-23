using Microsoft.EntityFrameworkCore;
using Vortex.Application.Common.Integrations;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class TelemetryService
{
    public async Task<Result<TelemetrySyncResult>> SyncExternalPositionsAsync(
        TelemetrySyncRequest request,
        CancellationToken cancellationToken = default)
    {
        if (_telemetryClient is null)
            return Result<TelemetrySyncResult>.Failure(
                "El cliente de integración de telemetría no está registrado.",
                "INTEGRATION_NOT_CONFIGURED");

        var syncResult = await _telemetryClient.SyncPositionsAsync(request, cancellationToken);
        if (!syncResult.IsSuccess)
            return syncResult;

        var unitCodes = syncResult.Value.Positions
            .Select(p => p.UnitCode.Trim().ToUpperInvariant())
            .Distinct()
            .ToList();

        var unitMap = await _dbContext.Units
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(u => u.CompanyId == request.CompanyId && !u.IsDeleted && unitCodes.Contains(u.EconomicNumber.ToUpper()))
            .ToDictionaryAsync(u => u.EconomicNumber.ToUpperInvariant(), u => u.Id, cancellationToken);

        foreach (var pos in syncResult.Value.Positions)
        {
            string code = pos.UnitCode.Trim().ToUpperInvariant();
            unitMap.TryGetValue(code, out int unitId);

            var fix = new VehiclePositionFix
            {
                CompanyId = request.CompanyId,
                UnitId = unitId,
                UnitEconomicNumber = code,
                DeviceId = code,
                ProviderName = pos.Provider,
                FixTimestampUtc = pos.FixTimestampUtc,
                ReceivedTimestampUtc = DateTime.UtcNow,
                Latitude = pos.Latitude,
                Longitude = pos.Longitude,
                SpeedKmH = pos.SpeedKmh,
                HeadingDegrees = pos.HeadingDegrees,
                IsIgnitionOn = pos.IgnitionOn,
                IsMoving = pos.SpeedKmh > 2.0,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "TELEMETRY_INTEGRATION"
            };

            _dbContext.VehiclePositionFixes.Add(fix);
            await _dbContext.SaveChangesAsync(cancellationToken);

            if (!string.IsNullOrWhiteSpace(pos.AlertCode))
            {
                _dbContext.TelemetryAlertEvents.Add(new TelemetryAlertEvent
                {
                    CompanyId = request.CompanyId,
                    UnitId = unitId,
                    UnitEconomicNumber = code,
                    VehiclePositionFixId = fix.Id,
                    AlertType = pos.AlertCode,
                    Severity = "ADVERTENCIA",
                    TimestampUtc = pos.FixTimestampUtc,
                    Latitude = pos.Latitude,
                    Longitude = pos.Longitude,
                    SpeedKmH = pos.SpeedKmh,
                    Message = $"Alerta externa {pos.AlertCode} ({pos.Provider})",
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = "TELEMETRY_INTEGRATION"
                });
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
        }

        return syncResult;
    }

    public Task<Result<TelemetryUnitPositionDto>> GetExternalUnitPositionAsync(
        int companyId,
        string unitCode,
        string? provider = null,
        CancellationToken cancellationToken = default)
    {
        if (_telemetryClient is null)
            return Task.FromResult(Result<TelemetryUnitPositionDto>.Failure(
                "El cliente de integración de telemetría no está registrado.",
                "INTEGRATION_NOT_CONFIGURED"));

        return _telemetryClient.GetUnitPositionAsync(companyId, unitCode, provider, cancellationToken);
    }
}
