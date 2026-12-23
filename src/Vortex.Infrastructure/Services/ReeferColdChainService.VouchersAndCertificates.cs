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
    public async Task<Result<ReeferFuelVoucherAndEfficiencyDto>> CreateReeferFuelVoucherAsync(RegisterReeferFuelVoucherDto dto, int companyId, string user, CancellationToken ct = default)
    {
        try
        {
            var trip = await _dbContext.ColdChainTripOrders
                .FirstOrDefaultAsync(t => t.Id == dto.ColdChainTripOrderId && t.CompanyId == companyId && !t.IsDeleted, ct);

            if (trip == null)
                return Result<ReeferFuelVoucherAndEfficiencyDto>.Failure($"No existe la orden de viaje ID {dto.ColdChainTripOrderId}.");

            var policy = _policyProvider.GetPolicy<IReeferColdChainPolicy>(companyId);

            var totalOperatingHours = dto.FinalEngineHours - dto.InitialEngineHours;
            var standardRate = policy.GetStandardReeferFuelConsumptionRatePerHour();
            var expectedLiters = totalOperatingHours * standardRate;
            var actualRate = totalOperatingHours > 0 ? Math.Round(dto.LoadedLiters / totalOperatingHours, 2) : 0.0m;

            var settlement = policy.CalculateFuelEfficiencyAndSettlement(
                totalOperatingHours,
                dto.LoadedLiters,
                dto.FuelUnitPrice);

            var voucherCount = await _dbContext.ReeferFuelVouchersAndEfficiencies
                .CountAsync(v => v.CompanyId == companyId, ct);
            var folio = $"VT-{DateTime.UtcNow.Year}-{(voucherCount + 1):D5}";

            var totalCost = Math.Round(dto.LoadedLiters * dto.FuelUnitPrice, 2);

            var voucher = new ReeferFuelVoucherAndEfficiency
            {
                CompanyId = companyId,
                ColdChainTripOrderId = dto.ColdChainTripOrderId,
                VoucherFolio = folio,
                ReeferEquipmentCode = dto.ReeferEquipmentCode.Trim(),
                TrailerEconomicNumber = dto.TrailerEconomicNumber.Trim(),
                OperatorName = dto.OperatorName.Trim(),
                InitialEngineHours = dto.InitialEngineHours,
                FinalEngineHours = dto.FinalEngineHours,
                TotalOperatingHours = totalOperatingHours,
                LoadedLiters = dto.LoadedLiters,
                StandardExpectedRateLitersPerHour = standardRate,
                ExpectedConsumptionLiters = expectedLiters,
                ActualRateLitersPerHour = actualRate,
                DifferenceLiters = settlement.DifferenceLiters,
                FuelUnitPrice = dto.FuelUnitPrice,
                TotalCostAmount = totalCost,
                ExcessiveConsumptionPenaltyAmount = settlement.PenaltyAmount,
                EfficiencyStatus = settlement.EfficiencyStatus,
                SettlementResolutionNotes = dto.SettlementResolutionNotes,
                ValidatedBy = dto.ValidatedBy,
                ValidatedAtUtc = DateTime.UtcNow,
                CreatedBy = user,
                CreatedAtUtc = DateTime.UtcNow
            };

            _dbContext.ReeferFuelVouchersAndEfficiencies.Add(voucher);
            await _dbContext.SaveChangesAsync(ct);

            return Result<ReeferFuelVoucherAndEfficiencyDto>.Success(MapToDto(voucher));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar vale de diésel thermo para viaje {TripOrderId}", dto.ColdChainTripOrderId);
            return Result<ReeferFuelVoucherAndEfficiencyDto>.Failure($"Error al registrar vale de combustible thermo: {ex.Message}");
        }
    }

    public async Task<PagedResult<ReeferFuelVoucherAndEfficiencyDto>> GetFuelVouchersAsync(int companyId, int page = 1, int pageSize = 20, CancellationToken ct = default)
    {
        var query = _dbContext.ReeferFuelVouchersAndEfficiencies
            .Where(v => v.CompanyId == companyId && !v.IsDeleted);

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(v => v.CreatedAtUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(v => MapToDto(v))
            .ToListAsync(ct);

        return PagedResult<ReeferFuelVoucherAndEfficiencyDto>.Create(items, page, pageSize, total);
    }

    public async Task<Result<PreCoolingInspectionCertificateDto>> CreatePreCoolingCertificateAsync(CreatePreCoolingInspectionCertificateDto dto, int companyId, string user, CancellationToken ct = default)
    {
        try
        {
            var count = await _dbContext.PreCoolingInspectionCertificates
                .CountAsync(c => c.CompanyId == companyId, ct);
            var folio = $"PREC-{DateTime.UtcNow.Year}-{(count + 1):D5}";

            var certificate = new PreCoolingInspectionCertificate
            {
                CompanyId = companyId,
                CertificateFolio = folio,
                TrailerEconomicNumber = dto.TrailerEconomicNumber.Trim(),
                ReeferEquipmentCode = dto.ReeferEquipmentCode.Trim(),
                InspectionYardLocation = dto.InspectionYardLocation.Trim(),
                InspectionDateUtc = DateTime.UtcNow,
                AmbientTemperatureCelsius = dto.AmbientTemperatureCelsius,
                InitialBoxTemperatureCelsius = dto.InitialBoxTemperatureCelsius,
                TargetPreCoolTemperatureCelsius = dto.TargetPreCoolTemperatureCelsius,
                FinalPreCoolTemperatureCelsius = dto.FinalPreCoolTemperatureCelsius,
                PreCoolingDurationMinutes = dto.PreCoolingDurationMinutes,
                AreDoorSealsIntact = dto.AreDoorSealsIntact,
                AreAirChutesInstalledAndFunctional = dto.AreAirChutesInstalledAndFunctional,
                IsDrainCleanAndUnobstructed = dto.IsDrainCleanAndUnobstructed,
                IsFloorGroovedForAirflow = dto.IsFloorGroovedForAirflow,
                IsInspectionApproved = dto.IsInspectionApproved,
                InspectorFullName = dto.InspectorFullName.Trim(),
                Observations = dto.Observations,
                CreatedBy = user,
                CreatedAtUtc = DateTime.UtcNow
            };

            _dbContext.PreCoolingInspectionCertificates.Add(certificate);

            if (certificate.IsInspectionApproved)
            {
                var activeTrips = await _dbContext.ColdChainTripOrders
                    .Where(t => t.CompanyId == companyId && !t.IsDeleted &&
                           (t.TrailerEconomicNumber == certificate.TrailerEconomicNumber || t.ReeferEquipmentCode == certificate.ReeferEquipmentCode) &&
                           !t.IsPreCoolingCertified)
                    .ToListAsync(ct);

                foreach (var trip in activeTrips)
                {
                    trip.IsPreCoolingCertified = true;
                    trip.PreCoolingCertifiedAtUtc = certificate.InspectionDateUtc;
                    trip.PreCoolingCertifiedBy = certificate.InspectorFullName;
                    trip.UpdatedAtUtc = DateTime.UtcNow;
                    trip.UpdatedBy = user;
                }
            }

            await _dbContext.SaveChangesAsync(ct);

            return Result<PreCoolingInspectionCertificateDto>.Success(MapToDto(certificate));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al generar certificado de pre-enfriado para remolque {Trailer}", dto.TrailerEconomicNumber);
            return Result<PreCoolingInspectionCertificateDto>.Failure($"Error al generar certificado: {ex.Message}");
        }
    }

    public async Task<PagedResult<PreCoolingInspectionCertificateDto>> GetPreCoolingCertificatesAsync(int companyId, int page = 1, int pageSize = 20, CancellationToken ct = default)
    {
        var query = _dbContext.PreCoolingInspectionCertificates
            .Where(c => c.CompanyId == companyId && !c.IsDeleted);

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(c => c.InspectionDateUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(c => MapToDto(c))
            .ToListAsync(ct);

        return PagedResult<PreCoolingInspectionCertificateDto>.Create(items, page, pageSize, total);
    }
}
