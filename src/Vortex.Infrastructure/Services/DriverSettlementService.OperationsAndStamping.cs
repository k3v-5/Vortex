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
    public async Task<Result<DriverTripSettlementDto>> CalculateFuelEconomyAsync(CalculateFuelEconomyDto dto, int companyId, string user, CancellationToken ct = default)
    {
        try
        {
            var settlement = await _dbContext.DriverTripSettlements
                .FirstOrDefaultAsync(s => s.Id == dto.DriverTripSettlementId && s.CompanyId == companyId && !s.IsDeleted, ct);

            if (settlement == null)
                return Result<DriverTripSettlementDto>.Failure($"No existe la liquidación ID {dto.DriverTripSettlementId}.");

            if (dto.TotalDieselLitersReal <= 0 || settlement.TotalDistanceKm <= 0)
                return Result<DriverTripSettlementDto>.Failure("Se requieren kilómetros totales y litros reales mayores a 0 para calcular rendimiento.");

            var policy = _policyProvider.GetPolicy<IDriverSettlementPolicy>(companyId);

            var actualKmPerLiter = Math.Round(settlement.TotalDistanceKm / dto.TotalDieselLitersReal, 2);
            var expectedLiters = Math.Round(settlement.TotalDistanceKm / policy.TargetFuelEconomyKmPerLiter, 2);

            var (bonusOrPenalty, resolution) = policy.CalculateFuelEconomyBonusOrPenalty(
                actualKmPerLiter,
                settlement.TotalDistanceKm,
                dto.FuelPricePerLiter);

            settlement.TotalDieselLitersReal = dto.TotalDieselLitersReal;
            settlement.TotalDieselLitersExpected = expectedLiters;
            settlement.AverageFuelEconomyKmPerLiter = actualKmPerLiter;
            settlement.FuelBonusOrPenaltyAmount = bonusOrPenalty;
            settlement.UpdatedAtUtc = DateTime.UtcNow;
            settlement.UpdatedBy = user;

            if (bonusOrPenalty > 0)
            {
                var perception = new DriverSettlementPerception
                {
                    CompanyId = companyId,
                    DriverTripSettlementId = settlement.Id,
                    PerceptionType = "BONO_COMBUSTIBLE",
                    Description = resolution,
                    Quantity = 1.0m,
                    UnitRate = bonusOrPenalty,
                    TotalAmount = bonusOrPenalty,
                    SatPerceptionCode = "038",
                    IsFiscalExempt = false,
                    CreatedBy = user,
                    CreatedAtUtc = DateTime.UtcNow
                };
                _dbContext.DriverSettlementPerceptions.Add(perception);
                settlement.TotalPerceptionsAmount += bonusOrPenalty;
            }
            else if (bonusOrPenalty < 0)
            {
                var penaltyAmount = Math.Abs(bonusOrPenalty);
                var deduction = new DriverSettlementDeduction
                {
                    CompanyId = companyId,
                    DriverTripSettlementId = settlement.Id,
                    DeductionType = "DESCUENTO_DIESEL_TRACTOR",
                    Description = resolution,
                    Amount = penaltyAmount,
                    SatDeductionCode = "004",
                    IsFiscalDeduction = true,
                    CreatedBy = user,
                    CreatedAtUtc = DateTime.UtcNow
                };
                _dbContext.DriverSettlementDeductions.Add(deduction);
                settlement.TotalDeductionsAmount += penaltyAmount;
            }

            settlement.NetPayableAmount = settlement.TotalPerceptionsAmount - settlement.TotalDeductionsAmount;
            await _dbContext.SaveChangesAsync(ct);

            return await GetSettlementByIdAsync(settlement.Id, companyId, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al calcular productividad diésel en liquidación {SettlementId}", dto.DriverTripSettlementId);
            return Result<DriverTripSettlementDto>.Failure($"Error al calcular rendimiento: {ex.Message}");
        }
    }

    public async Task<Result<DriverTripSettlementDto>> AuthorizeSettlementAsync(int settlementId, AuthorizeSettlementDto dto, int companyId, string user, CancellationToken ct = default)
    {
        try
        {
            var settlement = await _dbContext.DriverTripSettlements
                .FirstOrDefaultAsync(s => s.Id == settlementId && s.CompanyId == companyId && !s.IsDeleted, ct);

            if (settlement == null)
                return Result<DriverTripSettlementDto>.Failure($"No existe la liquidación ID {settlementId}.");

            if (dto.IsApproved)
            {
                settlement.Status = "AUTORIZADO";
                settlement.AuthorizedBy = dto.AuthorizedBy.Trim();
                settlement.AuthorizedAtUtc = DateTime.UtcNow;
                settlement.RejectionReason = null;
            }
            else
            {
                settlement.Status = "BORRADOR";
                settlement.RejectionReason = dto.RejectionReason?.Trim();
            }

            settlement.UpdatedAtUtc = DateTime.UtcNow;
            settlement.UpdatedBy = user;

            await _dbContext.SaveChangesAsync(ct);

            return await GetSettlementByIdAsync(settlementId, companyId, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al autorizar liquidación {SettlementId}", settlementId);
            return Result<DriverTripSettlementDto>.Failure($"Error al autorizar: {ex.Message}");
        }
    }

    public async Task<Result<DriverSettlementFiscalStampDto>> StampSettlementFiscalCfdiAsync(int settlementId, int companyId, string user, CancellationToken ct = default)
    {
        try
        {
            var settlement = await _dbContext.DriverTripSettlements
                .FirstOrDefaultAsync(s => s.Id == settlementId && s.CompanyId == companyId && !s.IsDeleted, ct);

            if (settlement == null)
                return Result<DriverSettlementFiscalStampDto>.Failure($"No existe la liquidación ID {settlementId}.");

            if (settlement.Status != "AUTORIZADO" && settlement.Status != "PAGADO")
                return Result<DriverSettlementFiscalStampDto>.Failure($"La liquidación debe estar AUTORIZADA para poder timbrarse ante el SAT (Estatus actual: {settlement.Status}).");

            var existingStamp = await _dbContext.DriverSettlementFiscalStamps
                .FirstOrDefaultAsync(f => f.DriverTripSettlementId == settlementId && f.CompanyId == companyId && !f.IsDeleted, ct);

            if (existingStamp != null && existingStamp.StampingStatus == "TIMBRADO_VALIDO")
                return Result<DriverSettlementFiscalStampDto>.Failure($"La liquidación ya cuenta con timbre fiscal vigente (UUID: {existingStamp.Uuid}).");

            var uuid = Guid.NewGuid().ToString().ToUpperInvariant();
            var stamp = new DriverSettlementFiscalStamp
            {
                CompanyId = companyId,
                DriverTripSettlementId = settlementId,
                Uuid = uuid,
                PacCertificateNumber = "30001000000500003412",
                StampedAtUtc = DateTime.UtcNow,
                PacProviderName = "EMULADOR_PAC_SAT_VORTEX",
                OriginalChainSat = $"||1.1|{uuid}|{DateTime.UtcNow:s}|SAT970701NN3|{settlement.NetPayableAmount}||",
                DigitalSealSat = Convert.ToBase64String(Guid.NewGuid().ToByteArray()),
                DigitalSealEmisor = Convert.ToBase64String(Guid.NewGuid().ToByteArray()),
                StampingStatus = "TIMBRADO_VALIDO",
                CreatedBy = user,
                CreatedAtUtc = DateTime.UtcNow
            };

            _dbContext.DriverSettlementFiscalStamps.Add(stamp);
            settlement.Status = "TIMBRADO";
            settlement.UpdatedAtUtc = DateTime.UtcNow;
            settlement.UpdatedBy = user;

            await _dbContext.SaveChangesAsync(ct);

            var stampDto = new DriverSettlementFiscalStampDto(
                stamp.Id,
                stamp.CompanyId,
                stamp.DriverTripSettlementId,
                stamp.Uuid,
                stamp.PacCertificateNumber,
                stamp.StampedAtUtc,
                stamp.PacProviderName,
                stamp.OriginalChainSat,
                stamp.DigitalSealSat,
                stamp.DigitalSealEmisor,
                stamp.StampingStatus,
                stamp.CancellationAckUuid,
                stamp.CancelledAtUtc
            );

            return Result<DriverSettlementFiscalStampDto>.Success(stampDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al timbrar liquidación {SettlementId}", settlementId);
            return Result<DriverSettlementFiscalStampDto>.Failure($"Error al timbrar CFDI: {ex.Message}");
        }
    }

    public async Task<Result<DriverTripSettlementDto>> DisburseSettlementAsync(int settlementId, string bankRef, int companyId, string user, CancellationToken ct = default)
    {
        try
        {
            var settlement = await _dbContext.DriverTripSettlements
                .FirstOrDefaultAsync(s => s.Id == settlementId && s.CompanyId == companyId && !s.IsDeleted, ct);

            if (settlement == null)
                return Result<DriverTripSettlementDto>.Failure($"No existe la liquidación ID {settlementId}.");

            settlement.Status = "PAGADO";
            settlement.BankReference = bankRef.Trim();
            settlement.DisbursedAtUtc = DateTime.UtcNow;
            settlement.UpdatedAtUtc = DateTime.UtcNow;
            settlement.UpdatedBy = user;

            await _dbContext.SaveChangesAsync(ct);

            return await GetSettlementByIdAsync(settlementId, companyId, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al dispersar pago para liquidación {SettlementId}", settlementId);
            return Result<DriverTripSettlementDto>.Failure($"Error al dispersar pago: {ex.Message}");
        }
    }
}
