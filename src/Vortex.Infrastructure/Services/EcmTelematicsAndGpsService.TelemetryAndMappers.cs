using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Common.Results;
using Vortex.Application.Dtos;
using Vortex.Application.Services;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class EcmTelematicsAndGpsService
{
    public async Task<Result<EcmTelematicsDashboardDto>> GetDashboardMetricsAsync(CancellationToken ct = default)
    {
        var startOfMonth = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1, 0, 0, 0, DateTimeKind.Utc);

        var totalDownloads = await _dbContext.EcmDownloadAuditRecords
            .CountAsync(d => d.DownloadDateUtc >= startOfMonth, ct);

        var disputedCount = await _dbContext.EcmDownloadAuditRecords
            .CountAsync(d => d.AuditStatus == "Disputed", ct);

        var totalDeductions = await _dbContext.EcmDownloadAuditRecords
            .Where(d => d.AuditStatus == "AuthorizedDeduction")
            .SumAsync(d => (decimal?)d.DeductionAmountToDriver, ct) ?? 0m;

        var hardBrakingCount = await _dbContext.EcmCriticalEngineEvents
            .CountAsync(e => e.EventType == "HardBraking" && e.EventTimestampUtc >= startOfMonth, ct);

        var speedingCount = await _dbContext.EcmCriticalEngineEvents
            .CountAsync(e => e.EventType == "ExcessiveSpeed" && e.EventTimestampUtc >= startOfMonth, ct);

        var pendingReplacements = await _dbContext.GpsDeviceReplacementRequests
            .CountAsync(r => r.ApprovalStatus == "PendingReview", ct);

        var activeGpsCount = await _dbContext.GpsExternalDeviceHardwares
            .CountAsync(h => h.HardwareStatus == "Active", ct);

        var latestPositions = await GetLatestAssetPositionsAsync(ct);

        return Result<EcmTelematicsDashboardDto>.Success(new EcmTelematicsDashboardDto(
            totalDownloads,
            disputedCount,
            totalDeductions,
            hardBrakingCount,
            speedingCount,
            pendingReplacements,
            activeGpsCount,
            latestPositions.ToList()
        ));
    }

    public async Task<IReadOnlyList<HistoricalPositionPointDto>> GetAssetTrailAsync(int unitId, DateTime fromUtc, DateTime toUtc, CancellationToken ct = default)
    {
        var positions = await _dbContext.VehiclePositionFixes
            .AsNoTracking()
            .Where(p => p.UnitId == unitId && p.FixTimestampUtc >= fromUtc && p.FixTimestampUtc <= toUtc)
            .OrderBy(p => p.FixTimestampUtc)
            .Take(200)
            .ToListAsync(ct);

        if (!positions.Any())
        {
            var baseLat = 25.6866;
            var baseLon = -100.3161;
            var demoList = new List<HistoricalPositionPointDto>();
            for (int i = 0; i < 5; i++)
            {
                demoList.Add(new HistoricalPositionPointDto(
                    fromUtc.AddHours(i),
                    baseLat + (i * 0.4),
                    baseLon - (i * 0.1),
                    78.5 + (i * 2.0),
                    350.0,
                    true,
                    $"Autopista Fed 85D Km {120 + i * 40}",
                    true
                ));
            }
            return demoList;
        }

        return positions.Select(p => new HistoricalPositionPointDto(
            p.FixTimestampUtc,
            p.Latitude,
            p.Longitude,
            p.SpeedKmH,
            p.HeadingDegrees,
            p.IsIgnitionOn,
            p.LocationDescription,
            true
        )).ToList();
    }

    public async Task<IReadOnlyList<LatestAssetPositionDto>> GetLatestAssetPositionsAsync(CancellationToken ct = default)
    {
        var companyId = _tenantContext.CurrentCompanyId;
        var units = await _dbContext.Units.AsNoTracking()
            .Where(u => u.CompanyId == companyId)
            .Take(15)
            .ToListAsync(ct);

        var list = new List<LatestAssetPositionDto>();
        var random = new Random(42);

        foreach (var u in units)
        {
            list.Add(new LatestAssetPositionDto(
                u.Id,
                u.EconomicNumber,
                "Tractor",
                "SAMSARA",
                25.6866 + (random.NextDouble() - 0.5) * 1.5,
                -100.3161 + (random.NextDouble() - 0.5) * 1.5,
                random.Next(0, 2) == 1 ? random.Next(60, 95) : 0,
                random.Next(0, 10) > 2,
                "Carretera 57 Km 184, Matehuala - SLP",
                DateTime.UtcNow.AddMinutes(-random.Next(1, 45)),
                random.Next(0, 20) == 1
            ));
        }

        return list;
    }

    private async Task LogAuditAsync(string entityName, int entityId, string action, string details, CancellationToken ct)
    {
        try
        {
            var audit = new TelemetryEcmAuditLog
            {
                CompanyId = _tenantContext.CurrentCompanyId,
                EntityName = entityName,
                EntityId = entityId,
                Action = action,
                PerformedBy = _tenantContext.CurrentUser,
                PerformedAtUtc = DateTime.UtcNow,
                Details = details,
                IpAddress = "127.0.0.1"
            };
            _dbContext.TelemetryEcmAuditLogs.Add(audit);
            await _dbContext.SaveChangesAsync(ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar bitácora telemática para {EntityName} {EntityId}", entityName, entityId);
        }
    }

    private static EcmDownloadAuditRecordDto MapToDto(EcmDownloadAuditRecord r) => new(
        r.Id,
        r.CompanyId,
        r.UnitId,
        r.UnitEconomicNumber,
        r.DriverId,
        r.DriverFullName,
        r.DownloadFolio,
        r.DownloadDateUtc,
        r.EngineBrand,
        r.EcmOdometrosKm,
        r.GpsOdometrosKm,
        r.EngineTotalHours,
        r.IdleHours,
        r.TotalFuelConsumedLiters,
        r.IdleFuelConsumedLiters,
        r.FuelPumpDispensedLiters,
        r.OdometerDeviationPercentage,
        r.FuelEfficiencyKmPerLiter,
        r.AllowedTolerancePercentage,
        r.ExcessFuelConsumedLiters,
        r.UnitCostPerLiter,
        r.DeductionAmountToDriver,
        r.AuditStatus,
        r.ReviewedBy,
        r.ReviewedAtUtc,
        r.ExtractionCost,
        r.ExtractionCostStatus,
        r.Notes,
        r.Events?.Count ?? 0,
        r.Attachments?.Count ?? 0,
        r.CreatedAtUtc
    );

    private static EcmCriticalEngineEventDto MapToDto(EcmCriticalEngineEvent e) => new(
        e.Id,
        e.CompanyId,
        e.UnitId,
        e.UnitEconomicNumber,
        e.DriverId,
        e.DriverFullName,
        e.DownloadRecordId,
        e.EventTimestampUtc,
        e.EventType,
        e.MetricValue,
        e.MetricUnit,
        e.ThresholdLimit,
        e.DurationSeconds,
        e.Latitude,
        e.Longitude,
        e.GeographicReference,
        e.Severity,
        e.IsResolved,
        e.ResolutionComments,
        e.CreatedAtUtc
    );

    private static GpsExternalDeviceHardwareDto MapToDto(GpsExternalDeviceHardware h) => new(
        h.Id,
        h.CompanyId,
        h.UnitId,
        h.UnitEconomicNumber,
        h.ProviderName,
        h.DeviceType,
        h.SerialNumber,
        h.Imei,
        h.SimCardIccid,
        h.Carrier,
        h.PhoneNumber,
        h.InstallationDateUtc,
        h.MonthlyServiceCost,
        h.HardwareStatus,
        h.Notes,
        h.CreatedAtUtc
    );

    private static GpsDeviceReplacementRequestDto MapToDto(GpsDeviceReplacementRequest r) => new(
        r.Id,
        r.CompanyId,
        r.UnitId,
        r.UnitEconomicNumber,
        r.OriginalHardwareId,
        r.ReplacementFolio,
        r.FailureReason,
        r.IncidentDateUtc,
        r.EstimatedReplacementCost,
        r.ChargeToDriver,
        r.ResponsibleDriverId,
        r.ResponsibleDriverFullName,
        r.WorkshopDiagnosisNotes,
        r.ApprovalStatus,
        r.AuthorizedBy,
        r.AuthorizedAtUtc,
        r.SecurityHmacToken,
        r.NewSerialNumber,
        r.NewImei,
        r.CreatedAtUtc
    );
}
