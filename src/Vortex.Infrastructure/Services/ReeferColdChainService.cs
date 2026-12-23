using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class ReeferColdChainService : IReeferColdChainService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ILogger<ReeferColdChainService> _logger;

    public ReeferColdChainService(
        VortexDbContext dbContext,
        ITenantPolicyProvider policyProvider,
        ILogger<ReeferColdChainService> logger)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _policyProvider = policyProvider ?? throw new ArgumentNullException(nameof(policyProvider));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<Result<ReeferColdChainDashboardSummaryDto>> GetDashboardSummaryAsync(int companyId, CancellationToken ct = default)
    {
        try
        {
            var activeTrips = await _dbContext.ColdChainTripOrders
                .Where(t => t.CompanyId == companyId && !t.IsDeleted && t.ColdChainStatus != "CERRADA_SATISFACTORIA")
                .ToListAsync(ct);

            var activeTripsCount = activeTrips.Count;
            var monitoredReefersCount = await _dbContext.ReeferUnitAssets
                .Where(r => r.CompanyId == companyId && !r.IsDeleted && r.OperationalStatus == "EN_RUTA")
                .CountAsync(ct);

            var activeExcursionsCount = activeTrips.Count(t => t.HasActiveThermalExcursion);
            var avgFleetTemp = activeTrips.Any()
                ? Math.Round(activeTrips.Average(t => t.CurrentReturnAirTempCelsius), 1)
                : 0.0m;

            var monthStart = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1, 0, 0, 0, DateTimeKind.Utc);
            var vouchersMonth = await _dbContext.ReeferFuelVouchersAndEfficiencies
                .Where(v => v.CompanyId == companyId && !v.IsDeleted && v.CreatedAtUtc >= monthStart)
                .ToListAsync(ct);

            var totalLoadedLiters = vouchersMonth.Sum(v => v.LoadedLiters);
            var totalPenalty = vouchersMonth.Sum(v => v.ExcessiveConsumptionPenaltyAmount);

            var todayStart = DateTime.UtcNow.Date;
            var certifiedPreCoolingsToday = await _dbContext.PreCoolingInspectionCertificates
                .Where(c => c.CompanyId == companyId && !c.IsDeleted && c.InspectionDateUtc >= todayStart && c.IsInspectionApproved)
                .CountAsync(ct);

            var summary = new ReeferColdChainDashboardSummaryDto(
                ActiveReeferTripsCount: activeTripsCount,
                MonitoredReefersCount: monitoredReefersCount,
                ActiveThermalExcursionsCount: activeExcursionsCount,
                AverageFleetTemperatureCelsius: avgFleetTemp,
                TotalReeferFuelLoadedMonthLiters: totalLoadedLiters,
                TotalFuelEfficiencyLossPenaltyAmount: totalPenalty,
                CertifiedPreCoolingsTodayCount: certifiedPreCoolingsToday
            );

            return Result<ReeferColdChainDashboardSummaryDto>.Success(summary);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener resumen de tablero de cadena de frío para empresa {CompanyId}", companyId);
            return Result<ReeferColdChainDashboardSummaryDto>.Failure($"Error al obtener resumen: {ex.Message}");
        }
    }

    public async Task<Result<ReeferUnitAssetDto>> CreateReeferUnitAssetAsync(CreateReeferUnitAssetDto dto, int companyId, string user, CancellationToken ct = default)
    {
        try
        {
            var exists = await _dbContext.ReeferUnitAssets
                .AnyAsync(r => r.CompanyId == companyId && r.EquipmentCode == dto.EquipmentCode && !r.IsDeleted, ct);

            if (exists)
            {
                return Result<ReeferUnitAssetDto>.Failure($"El código de termógrafo {dto.EquipmentCode} ya se encuentra registrado.");
            }

            var asset = new ReeferUnitAsset
            {
                CompanyId = companyId,
                EquipmentCode = dto.EquipmentCode.Trim().ToUpperInvariant(),
                SerialNumber = dto.SerialNumber.Trim(),
                Brand = dto.Brand.Trim().ToUpperInvariant(),
                Model = dto.Model.Trim(),
                ModelYear = dto.ModelYear,
                RefrigerantType = dto.RefrigerantType.Trim().ToUpperInvariant(),
                SupportedZonesCount = dto.SupportedZonesCount,
                EngineHoursAccumulated = dto.EngineHoursAccumulated,
                ElectricStandbyHoursAccumulated = 0,
                AssignedTrailerEconomicNumber = dto.AssignedTrailerEconomicNumber?.Trim() ?? string.Empty,
                AuxiliaryTankCapacityLiters = dto.AuxiliaryTankCapacityLiters,
                TelematicsModemImei = dto.TelematicsModemImei?.Trim() ?? string.Empty,
                OperationalStatus = "DISPONIBLE",
                Notes = dto.Notes ?? string.Empty,
                CreatedBy = user,
                CreatedAtUtc = DateTime.UtcNow
            };

            _dbContext.ReeferUnitAssets.Add(asset);
            await _dbContext.SaveChangesAsync(ct);

            var resultDto = MapToDto(asset);
            return Result<ReeferUnitAssetDto>.Success(resultDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al dar de alta termógrafo {EquipmentCode}", dto.EquipmentCode);
            return Result<ReeferUnitAssetDto>.Failure($"Error al crear equipo reefer: {ex.Message}");
        }
    }

    public async Task<PagedResult<ReeferUnitAssetDto>> GetReeferUnitAssetsAsync(int companyId, int page = 1, int pageSize = 20, string? search = null, CancellationToken ct = default)
    {
        var query = _dbContext.ReeferUnitAssets
            .Where(r => r.CompanyId == companyId && !r.IsDeleted);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLowerInvariant();
            query = query.Where(r => r.EquipmentCode.ToLower().Contains(s) ||
                                     r.SerialNumber.ToLower().Contains(s) ||
                                     r.AssignedTrailerEconomicNumber.ToLower().Contains(s));
        }

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderBy(r => r.EquipmentCode)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(r => MapToDto(r))
            .ToListAsync(ct);

        return PagedResult<ReeferUnitAssetDto>.Create(items, page, pageSize, total);
    }

    public async Task<Result<ReeferUnitAssetDto>> GetReeferUnitAssetByIdAsync(int id, int companyId, CancellationToken ct = default)
    {
        var asset = await _dbContext.ReeferUnitAssets
            .FirstOrDefaultAsync(r => r.Id == id && r.CompanyId == companyId && !r.IsDeleted, ct);

        if (asset == null)
            return Result<ReeferUnitAssetDto>.Failure($"No se encontró el termógrafo ID {id}.");

        return Result<ReeferUnitAssetDto>.Success(MapToDto(asset));
    }

    private static ReeferUnitAssetDto MapToDto(ReeferUnitAsset r) => new(
        r.Id,
        r.CompanyId,
        r.EquipmentCode,
        r.SerialNumber,
        r.Brand,
        r.Model,
        r.ModelYear,
        r.RefrigerantType,
        r.SupportedZonesCount,
        r.EngineHoursAccumulated,
        r.ElectricStandbyHoursAccumulated,
        r.AssignedTrailerEconomicNumber,
        r.AuxiliaryTankCapacityLiters,
        r.TelematicsModemImei,
        r.OperationalStatus,
        r.LastServiceDateUtc,
        r.NextServiceDueHours,
        r.Notes
    );

    private static ColdChainTripOrderDto MapToDto(ColdChainTripOrder t) => new(
        t.Id,
        t.CompanyId,
        t.AssignmentOrderId,
        t.AssignmentOrderFolio,
        t.ReeferUnitAssetId,
        t.ReeferEquipmentCode,
        t.UnitEconomicNumber,
        t.TrailerEconomicNumber,
        t.OperatorName,
        t.CargoType,
        t.TemperatureZone,
        t.TargetSetPointCelsius,
        t.MinAllowedTemperatureCelsius,
        t.MaxAllowedTemperatureCelsius,
        t.TemperatureToleranceMarginCelsius,
        t.RequiredReeferMode,
        t.CargoLoadingTemperatureCelsius,
        t.IsPreCoolingCertified,
        t.PreCoolingCertifiedAtUtc,
        t.PreCoolingCertifiedBy,
        t.CurrentReturnAirTempCelsius,
        t.CurrentSupplyAirTempCelsius,
        t.CurrentZone2TempCelsius,
        t.CurrentAmbientTempCelsius,
        t.CurrentFuelLevelPercent,
        t.CurrentReeferOperatingMode,
        t.HasActiveThermalExcursion,
        t.ThermalExcursionTotalMinutes,
        t.ColdChainStatus,
        t.QualityObservationNotes,
        t.CreatedAtUtc
    );

    private static ReeferTemperatureTelemetryDto MapToDto(ReeferTemperatureTelemetry m) => new(
        m.Id,
        m.CompanyId,
        m.ColdChainTripOrderId,
        m.ReeferUnitAssetId,
        m.ReeferEquipmentCode,
        m.TelemetryTimestampUtc,
        m.Latitude,
        m.Longitude,
        m.SetPointCelsius,
        m.ReturnAirTempCelsius,
        m.DischargeAirTempCelsius,
        m.Zone2TempCelsius,
        m.Zone3TempCelsius,
        m.AmbientTempCelsius,
        m.OperatingMode,
        m.EngineSpeedMode,
        m.FuelLevelPercent,
        m.BatteryVoltage,
        m.TotalEngineHours,
        m.IsDoorOpen,
        m.IsAlarmActive,
        m.ActiveAlarmCodes,
        m.IsDeviationDetected
    );

    private static ReeferFuelVoucherAndEfficiencyDto MapToDto(ReeferFuelVoucherAndEfficiency v) => new(
        v.Id,
        v.CompanyId,
        v.ColdChainTripOrderId,
        v.VoucherFolio,
        v.ReeferEquipmentCode,
        v.TrailerEconomicNumber,
        v.OperatorName,
        v.InitialEngineHours,
        v.FinalEngineHours,
        v.TotalOperatingHours,
        v.LoadedLiters,
        v.StandardExpectedRateLitersPerHour,
        v.ExpectedConsumptionLiters,
        v.ActualRateLitersPerHour,
        v.DifferenceLiters,
        v.FuelUnitPrice,
        v.TotalCostAmount,
        v.ExcessiveConsumptionPenaltyAmount,
        v.EfficiencyStatus,
        v.SettlementResolutionNotes,
        v.ValidatedBy,
        v.ValidatedAtUtc
    );

    private static PreCoolingInspectionCertificateDto MapToDto(PreCoolingInspectionCertificate c) => new(
        c.Id,
        c.CompanyId,
        c.CertificateFolio,
        c.TrailerEconomicNumber,
        c.ReeferEquipmentCode,
        c.InspectionYardLocation,
        c.InspectionDateUtc,
        c.AmbientTemperatureCelsius,
        c.InitialBoxTemperatureCelsius,
        c.TargetPreCoolTemperatureCelsius,
        c.FinalPreCoolTemperatureCelsius,
        c.PreCoolingDurationMinutes,
        c.AreDoorSealsIntact,
        c.AreAirChutesInstalledAndFunctional,
        c.IsDrainCleanAndUnobstructed,
        c.IsFloorGroovedForAirflow,
        c.IsInspectionApproved,
        c.InspectorFullName,
        c.Observations
    );
}
