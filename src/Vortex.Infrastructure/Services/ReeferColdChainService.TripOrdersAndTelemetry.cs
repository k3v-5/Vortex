using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class ReeferColdChainService
{
    public async Task<Result<ColdChainTripOrderDto>> CreateColdChainTripOrderAsync(CreateColdChainTripOrderDto dto, int companyId, string user, CancellationToken ct = default)
    {
        try
        {
            var policy = _policyProvider.GetPolicy<IReeferColdChainPolicy>(companyId);

            var reefer = await _dbContext.ReeferUnitAssets
                .FirstOrDefaultAsync(r => r.Id == dto.ReeferUnitAssetId && r.CompanyId == companyId && !r.IsDeleted, ct);

            if (reefer == null)
                return Result<ColdChainTripOrderDto>.Failure($"No existe el equipo de refrigeración ID {dto.ReeferUnitAssetId}.");

            if (dto.RequiredReeferMode == "CYCLE_SENTRY_START_STOP" && !policy.IsCycleSentryStartStopAllowed(dto.CargoType))
            {
                return Result<ColdChainTripOrderDto>.Failure(
                    $"La política de {policy.CompanyName} prohíbe el modo Start-Stop (Cycle-Sentry) para la carga {dto.CargoType}. Se exige modo CONTINUO obligatorio.");
            }

            var tolerance = policy.GetAllowedTemperatureToleranceMargin(dto.CargoType);

            var trip = new ColdChainTripOrder
            {
                CompanyId = companyId,
                AssignmentOrderId = dto.AssignmentOrderId,
                AssignmentOrderFolio = dto.AssignmentOrderFolio.Trim(),
                ReeferUnitAssetId = dto.ReeferUnitAssetId,
                ReeferEquipmentCode = reefer.EquipmentCode,
                UnitEconomicNumber = dto.UnitEconomicNumber.Trim(),
                TrailerEconomicNumber = dto.TrailerEconomicNumber.Trim(),
                OperatorName = dto.OperatorName.Trim(),
                CargoType = dto.CargoType.Trim().ToUpperInvariant(),
                TemperatureZone = dto.TemperatureZone.Trim().ToUpperInvariant(),
                TargetSetPointCelsius = dto.TargetSetPointCelsius,
                MinAllowedTemperatureCelsius = dto.MinAllowedTemperatureCelsius,
                MaxAllowedTemperatureCelsius = dto.MaxAllowedTemperatureCelsius,
                TemperatureToleranceMarginCelsius = tolerance,
                RequiredReeferMode = dto.RequiredReeferMode,
                CargoLoadingTemperatureCelsius = dto.CargoLoadingTemperatureCelsius,
                IsPreCoolingCertified = false,
                CurrentReturnAirTempCelsius = dto.TargetSetPointCelsius,
                CurrentSupplyAirTempCelsius = dto.TargetSetPointCelsius - 1.5m,
                CurrentAmbientTempCelsius = 24.0m,
                CurrentFuelLevelPercent = 100.0m,
                CurrentReeferOperatingMode = "COOL",
                HasActiveThermalExcursion = false,
                ThermalExcursionTotalMinutes = 0,
                ColdChainStatus = "OPTIMA",
                QualityObservationNotes = dto.QualityObservationNotes ?? string.Empty,
                CreatedBy = user,
                CreatedAtUtc = DateTime.UtcNow
            };

            reefer.OperationalStatus = "EN_RUTA";
            reefer.AssignedTrailerEconomicNumber = dto.TrailerEconomicNumber.Trim();

            _dbContext.ColdChainTripOrders.Add(trip);
            await _dbContext.SaveChangesAsync(ct);

            return Result<ColdChainTripOrderDto>.Success(MapToDto(trip));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear monitoreo de cadena de frío para viaje {AssignmentOrderFolio}", dto.AssignmentOrderFolio);
            return Result<ColdChainTripOrderDto>.Failure($"Error al iniciar monitoreo de viaje: {ex.Message}");
        }
    }

    public async Task<PagedResult<ColdChainTripOrderDto>> GetColdChainTripOrdersAsync(int companyId, int page = 1, int pageSize = 20, string? status = null, string? cargoType = null, CancellationToken ct = default)
    {
        var query = _dbContext.ColdChainTripOrders
            .Where(t => t.CompanyId == companyId && !t.IsDeleted);

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(t => t.ColdChainStatus == status);
        }

        if (!string.IsNullOrWhiteSpace(cargoType))
        {
            query = query.Where(t => t.CargoType == cargoType);
        }

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(t => t.CreatedAtUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(t => MapToDto(t))
            .ToListAsync(ct);

        return PagedResult<ColdChainTripOrderDto>.Create(items, page, pageSize, total);
    }

    public async Task<Result<ColdChainTripOrderDto>> GetColdChainTripOrderByIdAsync(int id, int companyId, CancellationToken ct = default)
    {
        var trip = await _dbContext.ColdChainTripOrders
            .FirstOrDefaultAsync(t => t.Id == id && t.CompanyId == companyId && !t.IsDeleted, ct);

        if (trip == null)
            return Result<ColdChainTripOrderDto>.Failure($"No se encontró la orden de cadena de frío ID {id}.");

        return Result<ColdChainTripOrderDto>.Success(MapToDto(trip));
    }

    public async Task<Result<ColdChainTripOrderDto>> CertifyPreCoolingAsync(int tripOrderId, int companyId, string certifiedBy, CancellationToken ct = default)
    {
        try
        {
            var trip = await _dbContext.ColdChainTripOrders
                .FirstOrDefaultAsync(t => t.Id == tripOrderId && t.CompanyId == companyId && !t.IsDeleted, ct);

            if (trip == null)
                return Result<ColdChainTripOrderDto>.Failure($"No existe el viaje de cadena de frío ID {tripOrderId}.");

            trip.IsPreCoolingCertified = true;
            trip.PreCoolingCertifiedAtUtc = DateTime.UtcNow;
            trip.PreCoolingCertifiedBy = certifiedBy;
            trip.UpdatedBy = certifiedBy;
            trip.UpdatedAtUtc = DateTime.UtcNow;

            await _dbContext.SaveChangesAsync(ct);
            return Result<ColdChainTripOrderDto>.Success(MapToDto(trip));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al certificar pre-enfriado para orden {TripOrderId}", tripOrderId);
            return Result<ColdChainTripOrderDto>.Failure($"Error al certificar pre-enfriado: {ex.Message}");
        }
    }

    public async Task<Result<ReeferTemperatureTelemetryDto>> IngestReeferTelemetryAsync(IngestReeferTelemetryDto dto, int companyId, string user, CancellationToken ct = default)
    {
        try
        {
            var trip = await _dbContext.ColdChainTripOrders
                .FirstOrDefaultAsync(t => t.Id == dto.ColdChainTripOrderId && t.CompanyId == companyId && !t.IsDeleted, ct);

            if (trip == null)
                return Result<ReeferTemperatureTelemetryDto>.Failure($"No existe la orden de viaje ID {dto.ColdChainTripOrderId}.");

            var policy = _policyProvider.GetPolicy<IReeferColdChainPolicy>(companyId);

            var delta = Math.Abs(dto.ReturnAirTempCelsius - dto.SetPointCelsius);
            var isDeviation = delta > trip.TemperatureToleranceMarginCelsius;

            if (isDeviation)
            {
                if (!trip.HasActiveThermalExcursion)
                {
                    trip.HasActiveThermalExcursion = true;
                    trip.ThermalExcursionStartedAtUtc = dto.TelemetryTimestampUtc;
                    trip.ThermalExcursionTotalMinutes = 5;
                }
                else
                {
                    trip.ThermalExcursionTotalMinutes += 5;
                }
            }
            else
            {
                trip.HasActiveThermalExcursion = false;
                trip.ThermalExcursionStartedAtUtc = null;
            }

            var evaluation = policy.EvaluateColdChainIntegrity(
                trip.CargoType,
                dto.SetPointCelsius,
                dto.ReturnAirTempCelsius,
                trip.ThermalExcursionTotalMinutes);

            trip.ColdChainStatus = evaluation.Status;
            trip.CurrentReturnAirTempCelsius = dto.ReturnAirTempCelsius;
            trip.CurrentSupplyAirTempCelsius = dto.DischargeAirTempCelsius;
            trip.CurrentZone2TempCelsius = dto.Zone2TempCelsius;
            trip.CurrentAmbientTempCelsius = dto.AmbientTempCelsius;
            trip.CurrentFuelLevelPercent = dto.FuelLevelPercent;
            trip.CurrentReeferOperatingMode = dto.OperatingMode;
            trip.QualityObservationNotes = evaluation.Reason;

            var telemetry = new ReeferTemperatureTelemetry
            {
                CompanyId = companyId,
                ColdChainTripOrderId = dto.ColdChainTripOrderId,
                ReeferUnitAssetId = dto.ReeferUnitAssetId,
                ReeferEquipmentCode = trip.ReeferEquipmentCode,
                TelemetryTimestampUtc = dto.TelemetryTimestampUtc,
                Latitude = dto.Latitude,
                Longitude = dto.Longitude,
                SetPointCelsius = dto.SetPointCelsius,
                ReturnAirTempCelsius = dto.ReturnAirTempCelsius,
                DischargeAirTempCelsius = dto.DischargeAirTempCelsius,
                Zone2TempCelsius = dto.Zone2TempCelsius,
                AmbientTempCelsius = dto.AmbientTempCelsius,
                OperatingMode = dto.OperatingMode,
                EngineSpeedMode = dto.EngineSpeedMode,
                FuelLevelPercent = dto.FuelLevelPercent,
                BatteryVoltage = dto.BatteryVoltage,
                TotalEngineHours = dto.TotalEngineHours,
                IsDoorOpen = dto.IsDoorOpen,
                IsAlarmActive = dto.IsAlarmActive,
                ActiveAlarmCodes = dto.ActiveAlarmCodes,
                IsDeviationDetected = isDeviation,
                CreatedBy = user,
                CreatedAtUtc = DateTime.UtcNow
            };

            _dbContext.ReeferTemperatureTelemetries.Add(telemetry);
            await _dbContext.SaveChangesAsync(ct);

            return Result<ReeferTemperatureTelemetryDto>.Success(MapToDto(telemetry));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al procesar ingesta telemática para viaje {TripOrderId}", dto.ColdChainTripOrderId);
            return Result<ReeferTemperatureTelemetryDto>.Failure($"Error al registrar telemetría: {ex.Message}");
        }
    }

    public async Task<PagedResult<ReeferTemperatureTelemetryDto>> GetTelemetryHistoryByTripAsync(int tripOrderId, int companyId, int page = 1, int pageSize = 50, CancellationToken ct = default)
    {
        var query = _dbContext.ReeferTemperatureTelemetries
            .Where(t => t.ColdChainTripOrderId == tripOrderId && t.CompanyId == companyId && !t.IsDeleted);

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(t => t.TelemetryTimestampUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(t => MapToDto(t))
            .ToListAsync(ct);

        return PagedResult<ReeferTemperatureTelemetryDto>.Create(items, page, pageSize, total);
    }
}
