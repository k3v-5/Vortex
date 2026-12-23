using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class DriverSettlementService
{
    public async Task<Result<DriverRouteLegPaymentDto>> CreateRouteLegAsync(AddRouteLegPaymentDto dto, int companyId, string user, CancellationToken ct = default)
    {
        try
        {
            var settlement = await _dbContext.DriverTripSettlements
                .FirstOrDefaultAsync(s => s.Id == dto.DriverTripSettlementId && s.CompanyId == companyId && !s.IsDeleted, ct);

            if (settlement == null)
                return Result<DriverRouteLegPaymentDto>.Failure($"No existe la liquidación ID {dto.DriverTripSettlementId}.");

            var policy = _policyProvider.GetPolicy<IDriverSettlementPolicy>(companyId);

            decimal rateOrPercent;
            decimal earnings;

            if (settlement.SettlementType == "COMISION_FLETE")
            {
                rateOrPercent = policy.DefaultCommissionFreightPercent;
                earnings = Math.Round(dto.FreightBilledAmount * (rateOrPercent / 100.0m), 2);
            }
            else
            {
                rateOrPercent = dto.IsLoadedLeg ? policy.DefaultRatePerKmLoaded : policy.DefaultRatePerKmEmpty;
                earnings = Math.Round(dto.DistanceKm * rateOrPercent, 2);
            }

            var leg = new DriverRouteLegPayment
            {
                CompanyId = companyId,
                DriverTripSettlementId = dto.DriverTripSettlementId,
                AssignmentOrderId = dto.AssignmentOrderId,
                AssignmentOrderFolio = dto.AssignmentOrderFolio.Trim(),
                RouteOrigin = dto.RouteOrigin.Trim(),
                RouteDestination = dto.RouteDestination.Trim(),
                DistanceKm = dto.DistanceKm,
                IsLoadedLeg = dto.IsLoadedLeg,
                FreightBilledAmount = dto.FreightBilledAmount,
                RatePerKmOrPercent = rateOrPercent,
                SubtotalLegEarnings = earnings,
                CreatedBy = user,
                CreatedAtUtc = DateTime.UtcNow
            };

            _dbContext.DriverRouteLegPayments.Add(leg);

            var perceptionType = settlement.SettlementType == "COMISION_FLETE" ? "COMISION_FLETE" : (dto.IsLoadedLeg ? "KM_CARGADO" : "KM_VACIO");
            var perceptionDesc = $"Tramo {dto.RouteOrigin} -> {dto.RouteDestination} ({dto.AssignmentOrderFolio})";

            var perception = new DriverSettlementPerception
            {
                CompanyId = companyId,
                DriverTripSettlementId = dto.DriverTripSettlementId,
                PerceptionType = perceptionType,
                Description = perceptionDesc,
                Quantity = settlement.SettlementType == "COMISION_FLETE" ? 1.0m : dto.DistanceKm,
                UnitRate = rateOrPercent,
                TotalAmount = earnings,
                SatPerceptionCode = "001",
                IsFiscalExempt = false,
                CreatedBy = user,
                CreatedAtUtc = DateTime.UtcNow
            };

            _dbContext.DriverSettlementPerceptions.Add(perception);

            if (dto.IsLoadedLeg)
                settlement.TotalLoadedDistanceKm += dto.DistanceKm;
            else
                settlement.TotalEmptyDistanceKm += dto.DistanceKm;

            settlement.TotalDistanceKm = settlement.TotalLoadedDistanceKm + settlement.TotalEmptyDistanceKm;
            settlement.TotalFreightInvoicedAmount += dto.FreightBilledAmount;
            settlement.TotalPerceptionsAmount += earnings;
            settlement.NetPayableAmount = settlement.TotalPerceptionsAmount - settlement.TotalDeductionsAmount;
            settlement.UpdatedAtUtc = DateTime.UtcNow;
            settlement.UpdatedBy = user;

            await _dbContext.SaveChangesAsync(ct);

            var legDto = new DriverRouteLegPaymentDto(
                leg.Id,
                leg.CompanyId,
                leg.DriverTripSettlementId,
                leg.AssignmentOrderId,
                leg.AssignmentOrderFolio,
                leg.RouteOrigin,
                leg.RouteDestination,
                leg.DistanceKm,
                leg.IsLoadedLeg,
                leg.FreightBilledAmount,
                leg.RatePerKmOrPercent,
                leg.SubtotalLegEarnings
            );

            return Result<DriverRouteLegPaymentDto>.Success(legDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al agregar tramo a liquidación {SettlementId}", dto.DriverTripSettlementId);
            return Result<DriverRouteLegPaymentDto>.Failure($"Error al agregar tramo: {ex.Message}");
        }
    }

    public async Task<Result<DriverSettlementPerceptionDto>> CreatePerceptionAsync(AddPerceptionDto dto, int companyId, string user, CancellationToken ct = default)
    {
        try
        {
            var settlement = await _dbContext.DriverTripSettlements
                .FirstOrDefaultAsync(s => s.Id == dto.DriverTripSettlementId && s.CompanyId == companyId && !s.IsDeleted, ct);

            if (settlement == null)
                return Result<DriverSettlementPerceptionDto>.Failure($"No existe la liquidación ID {dto.DriverTripSettlementId}.");

            var total = Math.Round(dto.Quantity * dto.UnitRate, 2);

            var perception = new DriverSettlementPerception
            {
                CompanyId = companyId,
                DriverTripSettlementId = dto.DriverTripSettlementId,
                PerceptionType = dto.PerceptionType.Trim(),
                Description = dto.Description.Trim(),
                Quantity = dto.Quantity,
                UnitRate = dto.UnitRate,
                TotalAmount = total,
                SatPerceptionCode = dto.SatPerceptionCode.Trim(),
                IsFiscalExempt = dto.IsFiscalExempt,
                CreatedBy = user,
                CreatedAtUtc = DateTime.UtcNow
            };

            _dbContext.DriverSettlementPerceptions.Add(perception);

            settlement.TotalPerceptionsAmount += total;
            settlement.NetPayableAmount = settlement.TotalPerceptionsAmount - settlement.TotalDeductionsAmount;
            settlement.UpdatedAtUtc = DateTime.UtcNow;
            settlement.UpdatedBy = user;

            await _dbContext.SaveChangesAsync(ct);

            var resultDto = new DriverSettlementPerceptionDto(
                perception.Id,
                perception.CompanyId,
                perception.DriverTripSettlementId,
                perception.PerceptionType,
                perception.Description,
                perception.Quantity,
                perception.UnitRate,
                perception.TotalAmount,
                perception.SatPerceptionCode,
                perception.IsFiscalExempt
            );

            return Result<DriverSettlementPerceptionDto>.Success(resultDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar percepción en liquidación {SettlementId}", dto.DriverTripSettlementId);
            return Result<DriverSettlementPerceptionDto>.Failure($"Error al agregar percepción: {ex.Message}");
        }
    }

    public async Task<Result<DriverSettlementDeductionDto>> CreateDeductionAsync(AddDeductionDto dto, int companyId, string user, CancellationToken ct = default)
    {
        try
        {
            var settlement = await _dbContext.DriverTripSettlements
                .FirstOrDefaultAsync(s => s.Id == dto.DriverTripSettlementId && s.CompanyId == companyId && !s.IsDeleted, ct);

            if (settlement == null)
                return Result<DriverSettlementDeductionDto>.Failure($"No existe la liquidación ID {dto.DriverTripSettlementId}.");

            var deduction = new DriverSettlementDeduction
            {
                CompanyId = companyId,
                DriverTripSettlementId = dto.DriverTripSettlementId,
                DeductionType = dto.DeductionType.Trim(),
                Description = dto.Description.Trim(),
                Amount = Math.Round(dto.Amount, 2),
                SatDeductionCode = dto.SatDeductionCode.Trim(),
                IsFiscalDeduction = dto.IsFiscalDeduction,
                SourceEntityId = dto.SourceEntityId,
                SourceReferenceFolio = dto.SourceReferenceFolio?.Trim(),
                CreatedBy = user,
                CreatedAtUtc = DateTime.UtcNow
            };

            _dbContext.DriverSettlementDeductions.Add(deduction);

            settlement.TotalDeductionsAmount += deduction.Amount;
            settlement.NetPayableAmount = settlement.TotalPerceptionsAmount - settlement.TotalDeductionsAmount;
            settlement.UpdatedAtUtc = DateTime.UtcNow;
            settlement.UpdatedBy = user;

            await _dbContext.SaveChangesAsync(ct);

            var resultDto = new DriverSettlementDeductionDto(
                deduction.Id,
                deduction.CompanyId,
                deduction.DriverTripSettlementId,
                deduction.DeductionType,
                deduction.Description,
                deduction.Amount,
                deduction.SatDeductionCode,
                deduction.IsFiscalDeduction,
                deduction.SourceEntityId,
                deduction.SourceReferenceFolio
            );

            return Result<DriverSettlementDeductionDto>.Success(resultDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar deducción en liquidación {SettlementId}", dto.DriverTripSettlementId);
            return Result<DriverSettlementDeductionDto>.Failure($"Error al agregar deducción: {ex.Message}");
        }
    }
}
