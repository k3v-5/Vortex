using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class EcmTelematicsAndGpsService
{
    public async Task<Result<GpsUnitPositionDetailLegacyDto?>> GetGpsUnitPositionDetailLegacyAsync(
        int companyId,
        int unitId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<GpsUnitPositionDetailLegacyDto?>.Failure("Empresa requerida.");
        if (unitId <= 0)
            return Result<GpsUnitPositionDetailLegacyDto?>.Failure("Unidad requerida.");

        var unit = await _dbContext.Units
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == unitId && u.CompanyId == companyId && !u.IsDeleted, ct);

        if (unit == null)
            return Result<GpsUnitPositionDetailLegacyDto?>.Failure("La unidad especificada no existe en la empresa.");

        var fix = await _dbContext.VehiclePositionFixes
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Include(f => f.EngineMetrics)
            .Where(f => f.CompanyId == companyId && f.UnitId == unitId && !f.IsDeleted)
            .OrderByDescending(f => f.FixTimestampUtc)
            .ThenByDescending(f => f.Id)
            .FirstOrDefaultAsync(ct);

        if (fix == null)
            return Result<GpsUnitPositionDetailLegacyDto?>.Success(null);

        return Result<GpsUnitPositionDetailLegacyDto?>.Success(MapPositionDetailDto(fix, unit));
    }

    public async Task<Result<IReadOnlyList<GpsUnitPositionDetailLegacyDto>>> GetGpsUnitPositionHistoryLegacyAsync(
        int companyId,
        int unitId,
        DateTime? fromUtc = null,
        DateTime? toUtc = null,
        int limit = 100,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<GpsUnitPositionDetailLegacyDto>>.Failure("Empresa requerida.");
        if (unitId <= 0)
            return Result<IReadOnlyList<GpsUnitPositionDetailLegacyDto>>.Failure("Unidad requerida.");

        var unit = await _dbContext.Units
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == unitId && u.CompanyId == companyId && !u.IsDeleted, ct);

        if (unit == null)
            return Result<IReadOnlyList<GpsUnitPositionDetailLegacyDto>>.Failure("La unidad especificada no existe en la empresa.");

        int safeLimit = Math.Clamp(limit, 1, 500);
        var query = _dbContext.VehiclePositionFixes
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Include(f => f.EngineMetrics)
            .Where(f => f.CompanyId == companyId && f.UnitId == unitId && !f.IsDeleted);

        if (fromUtc.HasValue)
            query = query.Where(f => f.FixTimestampUtc >= fromUtc.Value);
        if (toUtc.HasValue)
            query = query.Where(f => f.FixTimestampUtc <= toUtc.Value);

        var fixes = await query
            .OrderByDescending(f => f.FixTimestampUtc)
            .ThenByDescending(f => f.Id)
            .Take(safeLimit)
            .ToListAsync(ct);

        var result = fixes.Select(f => MapPositionDetailDto(f, unit)).ToList();
        return Result<IReadOnlyList<GpsUnitPositionDetailLegacyDto>>.Success(result);
    }

    public async Task<Result<GpsUnitPositionDetailLegacyDto>> SaveGpsUnitPositionDetailLegacyAsync(
        SaveGpsUnitPositionLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<GpsUnitPositionDetailLegacyDto>.Failure("Empresa requerida.");
        if (request.UnitId <= 0)
            return Result<GpsUnitPositionDetailLegacyDto>.Failure("Unidad requerida.");
        if (request.Latitude < -90.0 || request.Latitude > 90.0)
            return Result<GpsUnitPositionDetailLegacyDto>.Failure("Latitud fuera de rango (-90 a 90).");
        if (request.Longitude < -180.0 || request.Longitude > 180.0)
            return Result<GpsUnitPositionDetailLegacyDto>.Failure("Longitud fuera de rango (-180 a 180).");
        if (request.SpeedKmH < 0)
            return Result<GpsUnitPositionDetailLegacyDto>.Failure("La velocidad no puede ser negativa.");
        if (request.FuelLevelPercent < 0 || request.FuelLevelPercent > 100)
            return Result<GpsUnitPositionDetailLegacyDto>.Failure("El porcentaje de combustible debe estar entre 0 y 100.");

        var unit = await _dbContext.Units
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == request.UnitId && u.CompanyId == request.CompanyId && !u.IsDeleted, ct);

        if (unit == null)
            return Result<GpsUnitPositionDetailLegacyDto>.Failure("La unidad especificada no existe en la empresa.");

        var now = DateTime.UtcNow;
        var fixTimestamp = request.FixTimestampUtc ?? now;
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        var fix = new VehiclePositionFix
        {
            CompanyId = request.CompanyId,
            UnitId = unit.Id,
            UnitEconomicNumber = unit.EconomicNumber,
            DeviceId = string.IsNullOrWhiteSpace(request.DeviceId) ? $"GPS-{unit.Id}" : request.DeviceId.Trim(),
            ProviderName = string.IsNullOrWhiteSpace(request.ProviderName) ? "SAMSARA" : request.ProviderName.Trim().ToUpperInvariant(),
            FixTimestampUtc = fixTimestamp,
            ReceivedTimestampUtc = now,
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            SpeedKmH = request.SpeedKmH,
            HeadingDegrees = request.HeadingDegrees,
            AltitudeMeters = request.AltitudeMeters,
            LocationDescription = request.LocationDescription?.Trim() ?? string.Empty,
            IsIgnitionOn = request.IsIgnitionOn,
            IsMoving = request.SpeedKmH > 3.0,
            PanicButtonPressed = request.PanicButtonPressed,
            EngineCutOffActive = request.EngineCutOffActive,
            CreatedAtUtc = now,
            CreatedBy = actor,
            EngineMetrics = new VehicleEngineTelemetry
            {
                OdometerKm = request.OdometerKm,
                FuelLevelPercent = request.FuelLevelPercent,
                FuelLevelLiters = request.FuelLevelLiters,
                EngineRpm = request.EngineRpm,
                CoolantTemperatureCelsius = request.CoolantTemperatureCelsius,
                BatteryVoltage = request.BatteryVoltage,
                EngineHours = request.EngineHours,
                CreatedAtUtc = now,
                CreatedBy = actor
            }
        };

        _dbContext.VehiclePositionFixes.Add(fix);
        await _dbContext.SaveChangesAsync(ct);

        return Result<GpsUnitPositionDetailLegacyDto>.Success(MapPositionDetailDto(fix, unit));
    }

    private static GpsUnitPositionDetailLegacyDto MapPositionDetailDto(VehiclePositionFix fix, Unit unit) => new(
        fix.Id,
        fix.CompanyId,
        fix.UnitId,
        string.IsNullOrWhiteSpace(fix.UnitEconomicNumber) ? unit.EconomicNumber : fix.UnitEconomicNumber,
        unit.Plate,
        fix.DeviceId,
        fix.ProviderName,
        fix.FixTimestampUtc,
        fix.Latitude,
        fix.Longitude,
        fix.SpeedKmH,
        fix.HeadingDegrees,
        fix.AltitudeMeters,
        fix.LocationDescription,
        fix.IsIgnitionOn,
        fix.IsMoving,
        fix.PanicButtonPressed,
        fix.EngineCutOffActive,
        fix.EngineMetrics?.OdometerKm,
        fix.EngineMetrics?.FuelLevelPercent,
        fix.EngineMetrics?.FuelLevelLiters,
        fix.EngineMetrics?.EngineRpm,
        fix.EngineMetrics?.CoolantTemperatureCelsius,
        fix.EngineMetrics?.BatteryVoltage,
        fix.EngineMetrics?.EngineHours);
}
