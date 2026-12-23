using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class FleetMasterService
{
    public async Task<Result<AvlAssetPositionExtendedQueryResultLegacyDto>> QueryAvlAssetPositionsExtendedLegacyAsync(
        int companyId,
        string? assetName = null,
        int? ignitionState = null,
        string? locationFilter = null,
        string? providerName = null,
        string? showMode = null,
        string? ecmGpsConnection = null,
        string? assetType = null,
        decimal? minSpeedKmH = null,
        int? baseId = null,
        bool isInitialLoad = false,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<AvlAssetPositionExtendedQueryResultLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var baseQuery = _context.AvlAssetPositionExtendedLegacyRecords.AsNoTracking().Where(x => x.CompanyId == companyId);
        var assetTypes = await baseQuery.Select(x => x.AssetType).Where(t => t != "").Distinct().OrderBy(t => t).ToListAsync(ct);
        var bases = await baseQuery.Select(x => x.BaseName).Where(b => b != "").Distinct().OrderBy(b => b).ToListAsync(ct);

        if (isInitialLoad)
            return Result<AvlAssetPositionExtendedQueryResultLegacyDto>.Success(new(assetTypes, bases, new List<AvlAssetPositionExtendedLegacyDto>()));

        var filtered = ApplyExtendedAvlFilters(baseQuery, assetName, ignitionState, locationFilter, providerName, showMode, ecmGpsConnection, assetType, minSpeedKmH, baseId);
        var rows = await filtered.OrderBy(x => x.AssetName).ThenBy(x => x.Id).ToListAsync(ct);
        return Result<AvlAssetPositionExtendedQueryResultLegacyDto>.Success(new(assetTypes, bases, rows.Select(MapAvlExtendedDto).ToList()));
    }

    public async Task<Result<List<AvlAssetPositionExtendedLegacyDto>>> ExportAvlAssetPositionsExtendedLegacyAsync(
        int companyId,
        string? assetName = null,
        int? ignitionState = null,
        string? locationFilter = null,
        string? providerName = null,
        string? showMode = null,
        string? ecmGpsConnection = null,
        string? assetType = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<AvlAssetPositionExtendedLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = ApplyExtendedAvlFilters(
            _context.AvlAssetPositionExtendedLegacyRecords.AsNoTracking().Where(x => x.CompanyId == companyId),
            assetName, ignitionState, locationFilter, providerName, showMode, ecmGpsConnection, assetType, null, null);
        var rows = await query.OrderBy(x => x.AssetName).ToListAsync(ct);
        if (rows.Count == 0)
            return Result<List<AvlAssetPositionExtendedLegacyDto>>.Failure("Realice una consulta", "NO_ROWS_TO_EXPORT");

        return Result<List<AvlAssetPositionExtendedLegacyDto>>.Success(rows.Select(MapAvlExtendedDto).ToList());
    }

    public async Task<Result<AvlAssetPositionExtendedLegacyDto>> SaveAvlAssetPositionExtendedLegacyAsync(
        SaveAvlAssetPositionExtendedLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new SaveAvlAssetPositionExtendedLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<AvlAssetPositionExtendedLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        AvlAssetPositionExtendedLegacyRecord? entity = null;
        if (request.Id.HasValue && request.Id.Value > 0)
        {
            entity = await _context.AvlAssetPositionExtendedLegacyRecords
                .FirstOrDefaultAsync(x => x.Id == request.Id.Value && x.CompanyId == request.CompanyId, ct);
        }

        var actor = string.IsNullOrWhiteSpace(request.PerformedBy) ? "SYSTEM" : request.PerformedBy.Trim();
        if (entity is null)
        {
            entity = new AvlAssetPositionExtendedLegacyRecord { CompanyId = request.CompanyId, CreatedBy = actor };
            _context.AvlAssetPositionExtendedLegacyRecords.Add(entity);
        }
        else
        {
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = actor;
        }

        entity.MobileAssetId = request.MobileAssetId;
        entity.AssetName = request.AssetName.Trim().ToUpperInvariant();
        entity.AssetType = request.AssetType?.Trim().ToUpperInvariant() ?? string.Empty;
        entity.BaseId = request.BaseId;
        entity.BaseName = request.BaseName?.Trim().ToUpperInvariant() ?? string.Empty;
        entity.ProviderName = request.ProviderName?.Trim().ToUpperInvariant() ?? string.Empty;
        entity.EcmGpsConnection = request.EcmGpsConnection?.Trim().ToUpperInvariant() ?? string.Empty;
        entity.ShowMode = string.IsNullOrWhiteSpace(request.ShowMode) ? "TODOS" : request.ShowMode.Trim().ToUpperInvariant();
        entity.IgnitionOn = request.IgnitionOn;
        entity.SpeedKmH = request.SpeedKmH;
        entity.LocationDescription = request.LocationDescription?.Trim() ?? string.Empty;
        entity.Latitude = request.Latitude;
        entity.Longitude = request.Longitude;
        entity.RowColor = string.IsNullOrWhiteSpace(request.RowColor) ? "#" : request.RowColor.Trim();
        entity.BitacoraFolio = request.BitacoraFolio?.Trim().ToUpperInvariant() ?? string.Empty;
        entity.DriverName = request.DriverName?.Trim() ?? string.Empty;
        entity.Trailer1Code = request.Trailer1Code?.Trim().ToUpperInvariant() ?? string.Empty;
        entity.RouteSummary = request.RouteSummary?.Trim() ?? string.Empty;
        entity.ClientName = request.ClientName?.Trim() ?? string.Empty;

        await _context.SaveChangesAsync(ct);
        return Result<AvlAssetPositionExtendedLegacyDto>.Success(MapAvlExtendedDto(entity));
    }

    public async Task<Result<List<FleetGpsLivePositionLegacyDto>>> QueryFleetGpsLivePositionsLegacyAsync(
        int companyId,
        string? unitEconomicNumber = null,
        string? providerName = null,
        bool? isMoving = null,
        bool onlyPanic = false,
        string? search = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<FleetGpsLivePositionLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _context.VehiclePositionFixes.AsNoTracking().Where(p => !p.IsDeleted && p.CompanyId == companyId);
        if (!string.IsNullOrWhiteSpace(unitEconomicNumber))
            query = query.Where(p => p.UnitEconomicNumber.ToUpper().Contains(unitEconomicNumber.Trim().ToUpperInvariant()));
        if (!string.IsNullOrWhiteSpace(providerName) && !string.Equals(providerName.Trim(), "TODOS", StringComparison.OrdinalIgnoreCase))
            query = query.Where(p => p.ProviderName.ToUpper() == providerName.Trim().ToUpperInvariant());
        if (isMoving.HasValue)
            query = query.Where(p => p.IsMoving == isMoving.Value);
        if (onlyPanic)
            query = query.Where(p => p.PanicButtonPressed);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToUpperInvariant();
            query = query.Where(p => p.UnitEconomicNumber.ToUpper().Contains(term) || p.LocationDescription.ToUpper().Contains(term) || p.DeviceId.ToUpper().Contains(term));
        }

        var rows = await query.OrderByDescending(p => p.FixTimestampUtc).ThenByDescending(p => p.Id).ToListAsync(ct);
        return Result<List<FleetGpsLivePositionLegacyDto>>.Success(rows.Select(p => new FleetGpsLivePositionLegacyDto(
            p.Id, p.CompanyId, p.UnitId, p.UnitEconomicNumber, p.DeviceId, p.ProviderName,
            p.FixTimestampUtc, p.Latitude, p.Longitude, p.SpeedKmH, p.LocationDescription,
            p.IsIgnitionOn, p.IsMoving, p.PanicButtonPressed)).ToList());
    }

    public async Task<Result<List<FleetEngineTelemetryHistoryLegacyDto>>> QueryFleetEngineTelemetryHistoryLegacyAsync(
        int companyId,
        string? unitEconomicNumber = null,
        string? locationFilter = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<FleetEngineTelemetryHistoryLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _context.VehiclePositionFixes
            .AsNoTracking()
            .Include(p => p.EngineMetrics)
            .Where(p => !p.IsDeleted && p.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(unitEconomicNumber))
            query = query.Where(p => p.UnitEconomicNumber.ToUpper().Contains(unitEconomicNumber.Trim().ToUpperInvariant()));
        if (!string.IsNullOrWhiteSpace(locationFilter))
            query = query.Where(p => p.LocationDescription.ToUpper().Contains(locationFilter.Trim().ToUpperInvariant()));
        if (startDateUtc.HasValue)
            query = query.Where(p => p.FixTimestampUtc >= startDateUtc.Value.Date);
        if (endDateUtc.HasValue)
            query = query.Where(p => p.FixTimestampUtc < endDateUtc.Value.Date.AddDays(1));

        var rows = await query.OrderByDescending(p => p.FixTimestampUtc).ThenByDescending(p => p.Id).ToListAsync(ct);
        return Result<List<FleetEngineTelemetryHistoryLegacyDto>>.Success(rows.Select(p => new FleetEngineTelemetryHistoryLegacyDto(
            p.Id, p.UnitEconomicNumber, p.FixTimestampUtc, p.Latitude, p.Longitude, p.SpeedKmH, p.HeadingDegrees,
            p.EngineMetrics?.OdometerKm ?? 0, p.EngineMetrics?.FuelLevelPercent ?? 0,
            p.EngineMetrics?.BatteryVoltage ?? 0, p.EngineMetrics?.EngineRpm ?? 0)).ToList());
    }

    public async Task<Result<FleetEngineTelemetryHistoryLegacyDto>> SaveFleetGpsTelemetryPingLegacyAsync(
        SaveFleetGpsTelemetryPingLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new SaveFleetGpsTelemetryPingLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<FleetEngineTelemetryHistoryLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var ts = request.FixTimestampUtc ?? DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(request.PerformedBy) ? "SYSTEM" : request.PerformedBy.Trim();
        var fix = new VehiclePositionFix
        {
            CompanyId = request.CompanyId,
            UnitId = request.UnitId,
            UnitEconomicNumber = request.UnitEconomicNumber.Trim().ToUpperInvariant(),
            DeviceId = request.DeviceId.Trim(),
            ProviderName = string.IsNullOrWhiteSpace(request.ProviderName) ? "SAMSARA" : request.ProviderName.Trim().ToUpperInvariant(),
            FixTimestampUtc = ts,
            ReceivedTimestampUtc = ts,
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            SpeedKmH = request.SpeedKmH,
            HeadingDegrees = request.HeadingDegrees,
            LocationDescription = request.LocationDescription?.Trim() ?? string.Empty,
            IsIgnitionOn = request.IsIgnitionOn,
            IsMoving = request.SpeedKmH > 3.0,
            PanicButtonPressed = request.PanicButtonPressed,
            CreatedBy = actor,
            EngineMetrics = new VehicleEngineTelemetry
            {
                OdometerKm = request.OdometerKm,
                FuelLevelPercent = request.FuelLevelPercent,
                EngineRpm = request.EngineRpm,
                BatteryVoltage = request.BatteryVoltage,
                CreatedBy = actor
            }
        };
        _context.VehiclePositionFixes.Add(fix);
        await _context.SaveChangesAsync(ct);

        return Result<FleetEngineTelemetryHistoryLegacyDto>.Success(new FleetEngineTelemetryHistoryLegacyDto(
            fix.Id, fix.UnitEconomicNumber, fix.FixTimestampUtc, fix.Latitude, fix.Longitude, fix.SpeedKmH, fix.HeadingDegrees,
            fix.EngineMetrics.OdometerKm, fix.EngineMetrics.FuelLevelPercent, fix.EngineMetrics.BatteryVoltage, fix.EngineMetrics.EngineRpm));
    }

    private static IQueryable<AvlAssetPositionExtendedLegacyRecord> ApplyExtendedAvlFilters(
        IQueryable<AvlAssetPositionExtendedLegacyRecord> query,
        string? assetName, int? ignitionState, string? locationFilter, string? providerName,
        string? showMode, string? ecmGpsConnection, string? assetType, decimal? minSpeedKmH, int? baseId)
    {
        if (!string.IsNullOrWhiteSpace(assetName))
            query = query.Where(x => x.AssetName.ToUpper().Contains(assetName.Trim().ToUpperInvariant()));
        if (ignitionState == 1) query = query.Where(x => x.IgnitionOn);
        else if (ignitionState == 0) query = query.Where(x => !x.IgnitionOn);
        if (!string.IsNullOrWhiteSpace(locationFilter))
            query = query.Where(x => x.LocationDescription.ToUpper().Contains(locationFilter.Trim().ToUpperInvariant()));
        if (!string.IsNullOrWhiteSpace(providerName))
            query = query.Where(x => x.ProviderName.ToUpper().Contains(providerName.Trim().ToUpperInvariant()));
        if (!string.IsNullOrWhiteSpace(showMode) && !string.Equals(showMode.Trim(), "TODOS", StringComparison.OrdinalIgnoreCase))
            query = query.Where(x => x.ShowMode == showMode.Trim().ToUpperInvariant());
        if (!string.IsNullOrWhiteSpace(ecmGpsConnection))
            query = query.Where(x => x.EcmGpsConnection == ecmGpsConnection.Trim().ToUpperInvariant());
        if (!string.IsNullOrWhiteSpace(assetType) && !string.Equals(assetType.Trim(), "SELECCIONE", StringComparison.OrdinalIgnoreCase))
            query = query.Where(x => x.AssetType == assetType.Trim().ToUpperInvariant());
        if (minSpeedKmH.HasValue && minSpeedKmH.Value > 0)
            query = query.Where(x => x.SpeedKmH >= minSpeedKmH.Value);
        if (baseId.HasValue && baseId.Value > 0)
            query = query.Where(x => x.BaseId == baseId.Value);
        return query;
    }

    private static AvlAssetPositionExtendedLegacyDto MapAvlExtendedDto(AvlAssetPositionExtendedLegacyRecord x) => new(
        x.Id, x.CompanyId, x.MobileAssetId, x.AssetName, x.AssetType, x.BaseId, x.BaseName,
        x.ProviderName, x.EcmGpsConnection, x.ShowMode, x.IgnitionOn, x.SpeedKmH, x.LocationDescription,
        x.Latitude, x.Longitude, x.RowColor, x.BitacoraFolio, x.DriverName, x.Trailer1Code, x.RouteSummary, x.ClientName);
}
