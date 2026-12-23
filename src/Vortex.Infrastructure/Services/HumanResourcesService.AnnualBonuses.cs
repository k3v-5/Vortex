using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class HumanResourcesService
{
    public async Task<Result<IReadOnlyList<AnnualBonusResponseDto>>> GetAnnualBonusesAsync(int? companyId, int fiscalYear, CancellationToken cancellationToken = default)
    {
        try
        {
            int effectiveCompanyId = companyId ?? 1;
            var items = await _context.AnnualBonusCalculations
                .Where(b => b.CompanyId == effectiveCompanyId && b.FiscalYear == fiscalYear && !b.IsDeleted)
                .OrderBy(b => b.EmployeeFullName)
                .Select(b => new AnnualBonusResponseDto(
                    b.Id,
                    b.CompanyId,
                    b.FiscalYear,
                    b.EmployeeId,
                    b.EmployeeNumber,
                    b.EmployeeFullName,
                    b.HireDateUtc,
                    b.DaysWorkedInYear,
                    b.DailyBaseSalary,
                    b.EntitledBonusDays,
                    b.GrossBonusAmount,
                    b.ExemptBonusAmount,
                    b.TaxableBonusAmount,
                    b.IsrWithholdingAmount,
                    b.NetBonusAmountToPay,
                    b.Status,
                    b.BankDisbursementReference,
                    b.DisbursedAtUtc,
                    b.Notes,
                    b.CreatedAtUtc
                ))
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyList<AnnualBonusResponseDto>>.Success(items);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar aguinaldos");
            return Result<IReadOnlyList<AnnualBonusResponseDto>>.Failure($"Error al consultar aguinaldos: {ex.Message}");
        }
    }

    public async Task<Result<AnnualBonusResponseDto>> CalculateAnnualBonusAsync(CalculateAnnualBonusDto dto, CancellationToken cancellationToken = default)
    {
        try
        {
            var policy = _policyProvider.GetPolicy<IHumanResourcesPolicy>(dto.CompanyId);

            int bonusDays = policy.GetEntitledAnnualBonusDays();
            decimal proportionalFactor = Math.Min(1.0m, (decimal)dto.DaysWorkedInYear / 365m);
            decimal grossAmount = Math.Round(dto.DailyBaseSalary * bonusDays * proportionalFactor, 2);

            decimal exemptLimit = policy.CalculateUmaExemptionAmount(dto.UmaDailyValue, 30);
            decimal exemptAmount = Math.Min(grossAmount, exemptLimit);
            decimal taxableAmount = Math.Max(0, grossAmount - exemptAmount);

            decimal isrWithholding = Math.Round(taxableAmount * 0.12m, 2);
            decimal netAmount = Math.Max(0, grossAmount - isrWithholding);

            var existing = await _context.AnnualBonusCalculations
                .FirstOrDefaultAsync(b => b.CompanyId == dto.CompanyId && b.FiscalYear == dto.FiscalYear && b.EmployeeId == dto.EmployeeId && !b.IsDeleted, cancellationToken);

            if (existing != null)
            {
                existing.DaysWorkedInYear = dto.DaysWorkedInYear;
                existing.DailyBaseSalary = dto.DailyBaseSalary;
                existing.EntitledBonusDays = bonusDays;
                existing.GrossBonusAmount = grossAmount;
                existing.ExemptBonusAmount = exemptAmount;
                existing.TaxableBonusAmount = taxableAmount;
                existing.IsrWithholdingAmount = isrWithholding;
                existing.NetBonusAmountToPay = netAmount;
                existing.Status = "CALCULADO";
                existing.UpdatedAtUtc = DateTime.UtcNow;
                existing.UpdatedBy = "SYSTEM";
            }
            else
            {
                existing = new AnnualBonusCalculation
                {
                    CompanyId = dto.CompanyId,
                    FiscalYear = dto.FiscalYear,
                    EmployeeId = dto.EmployeeId,
                    EmployeeNumber = dto.EmployeeNumber,
                    EmployeeFullName = dto.EmployeeFullName,
                    HireDateUtc = dto.HireDateUtc,
                    DaysWorkedInYear = dto.DaysWorkedInYear,
                    DailyBaseSalary = dto.DailyBaseSalary,
                    EntitledBonusDays = bonusDays,
                    GrossBonusAmount = grossAmount,
                    ExemptBonusAmount = exemptAmount,
                    TaxableBonusAmount = taxableAmount,
                    IsrWithholdingAmount = isrWithholding,
                    NetBonusAmountToPay = netAmount,
                    Status = "CALCULADO",
                    Notes = dto.Notes ?? string.Empty
                };
                _context.AnnualBonusCalculations.Add(existing);
            }

            await _context.SaveChangesAsync(cancellationToken);

            var resultDto = new AnnualBonusResponseDto(
                existing.Id,
                existing.CompanyId,
                existing.FiscalYear,
                existing.EmployeeId,
                existing.EmployeeNumber,
                existing.EmployeeFullName,
                existing.HireDateUtc,
                existing.DaysWorkedInYear,
                existing.DailyBaseSalary,
                existing.EntitledBonusDays,
                existing.GrossBonusAmount,
                existing.ExemptBonusAmount,
                existing.TaxableBonusAmount,
                existing.IsrWithholdingAmount,
                existing.NetBonusAmountToPay,
                existing.Status,
                existing.BankDisbursementReference,
                existing.DisbursedAtUtc,
                existing.Notes,
                existing.CreatedAtUtc
            );

            return Result<AnnualBonusResponseDto>.Success(resultDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al calcular aguinaldo");
            return Result<AnnualBonusResponseDto>.Failure($"Error al calcular aguinaldo: {ex.Message}");
        }
    }

    public async Task<Result<AnnualBonusResponseDto>> DisburseAnnualBonusAsync(DisburseAnnualBonusDto dto, int? companyId, CancellationToken cancellationToken = default)
    {
        try
        {
            int effectiveCompanyId = companyId ?? 1;
            var bonus = await _context.AnnualBonusCalculations
                .FirstOrDefaultAsync(b => b.Id == dto.BonusId && b.CompanyId == effectiveCompanyId && !b.IsDeleted, cancellationToken);

            if (bonus == null)
                return Result<AnnualBonusResponseDto>.Failure("Cálculo de aguinaldo no encontrado.");

            bonus.Status = "DISPERSADO";
            bonus.BankDisbursementReference = dto.BankDisbursementReference;
            bonus.DisbursedAtUtc = DateTime.UtcNow;
            if (!string.IsNullOrEmpty(dto.Notes))
                bonus.Notes = $"{bonus.Notes} | {dto.Notes}".Trim();

            bonus.UpdatedAtUtc = DateTime.UtcNow;
            bonus.UpdatedBy = "TESORERIA";

            await _context.SaveChangesAsync(cancellationToken);

            var resultDto = new AnnualBonusResponseDto(
                bonus.Id,
                bonus.CompanyId,
                bonus.FiscalYear,
                bonus.EmployeeId,
                bonus.EmployeeNumber,
                bonus.EmployeeFullName,
                bonus.HireDateUtc,
                bonus.DaysWorkedInYear,
                bonus.DailyBaseSalary,
                bonus.EntitledBonusDays,
                bonus.GrossBonusAmount,
                bonus.ExemptBonusAmount,
                bonus.TaxableBonusAmount,
                bonus.IsrWithholdingAmount,
                bonus.NetBonusAmountToPay,
                bonus.Status,
                bonus.BankDisbursementReference,
                bonus.DisbursedAtUtc,
                bonus.Notes,
                bonus.CreatedAtUtc
            );

            return Result<AnnualBonusResponseDto>.Success(resultDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al dispersar aguinaldo");
            return Result<AnnualBonusResponseDto>.Failure($"Error al dispersar aguinaldo: {ex.Message}");
        }
    }
}
