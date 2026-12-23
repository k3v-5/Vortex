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
    public async Task<Result<IReadOnlyList<ProfitSharingDistributionResponseDto>>> GetProfitSharingDistributionsAsync(int? companyId, int fiscalYear, CancellationToken cancellationToken = default)
    {
        try
        {
            int effectiveCompanyId = companyId ?? 1;
            var items = await _context.ProfitSharingDistributions
                .Where(p => p.CompanyId == effectiveCompanyId && p.FiscalYear == fiscalYear && !p.IsDeleted)
                .OrderBy(p => p.EmployeeFullName)
                .Select(p => new ProfitSharingDistributionResponseDto(
                    p.Id,
                    p.CompanyId,
                    p.FiscalYear,
                    p.EmployeeId,
                    p.EmployeeFullName,
                    p.DaysWorkedInYear,
                    p.AnnualWagesEarned,
                    p.AmountByDaysWorked,
                    p.AmountByWagesEarned,
                    p.TotalPtuGrossAmount,
                    p.PtuCappedAmount,
                    p.ExemptPtuAmount,
                    p.TaxablePtuAmount,
                    p.IsrWithholdingAmount,
                    p.NetPtuAmountToPay,
                    p.Status,
                    p.BankDisbursementReference,
                    p.DisbursedAtUtc,
                    p.Notes,
                    p.CreatedAtUtc
                ))
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyList<ProfitSharingDistributionResponseDto>>.Success(items);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar reparto de utilidades PTU");
            return Result<IReadOnlyList<ProfitSharingDistributionResponseDto>>.Failure($"Error al consultar PTU: {ex.Message}");
        }
    }

    public async Task<Result<ProfitSharingDistributionResponseDto>> CalculateProfitSharingAsync(CalculateProfitSharingDto dto, CancellationToken cancellationToken = default)
    {
        try
        {
            var policy = _policyProvider.GetPolicy<IHumanResourcesPolicy>(dto.CompanyId);

            decimal halfPool = dto.TotalDistributablePool / 2m;
            decimal factorDays = dto.TotalCompanyDaysWorked > 0 ? halfPool / dto.TotalCompanyDaysWorked : 0m;
            decimal factorWages = dto.TotalCompanyWagesEarned > 0 ? halfPool / dto.TotalCompanyWagesEarned : 0m;

            decimal amountDays = Math.Round(dto.DaysWorkedInYear * factorDays, 2);
            decimal amountWages = Math.Round(dto.AnnualWagesEarned * factorWages, 2);
            decimal grossPtu = amountDays + amountWages;

            decimal exemptLimit = policy.CalculateUmaExemptionAmount(dto.UmaDailyValue, 15);
            decimal exemptPtu = Math.Min(grossPtu, exemptLimit);
            decimal taxablePtu = Math.Max(0, grossPtu - exemptPtu);

            decimal isr = Math.Round(taxablePtu * 0.15m, 2);
            decimal netPtu = Math.Max(0, grossPtu - isr);

            var existing = await _context.ProfitSharingDistributions
                .FirstOrDefaultAsync(p => p.CompanyId == dto.CompanyId && p.FiscalYear == dto.FiscalYear && p.EmployeeId == dto.EmployeeId && !p.IsDeleted, cancellationToken);

            if (existing != null)
            {
                existing.DaysWorkedInYear = dto.DaysWorkedInYear;
                existing.AnnualWagesEarned = dto.AnnualWagesEarned;
                existing.AmountByDaysWorked = amountDays;
                existing.AmountByWagesEarned = amountWages;
                existing.TotalPtuGrossAmount = grossPtu;
                existing.PtuCappedAmount = grossPtu;
                existing.ExemptPtuAmount = exemptPtu;
                existing.TaxablePtuAmount = taxablePtu;
                existing.IsrWithholdingAmount = isr;
                existing.NetPtuAmountToPay = netPtu;
                existing.Status = "CALCULADO";
                existing.UpdatedAtUtc = DateTime.UtcNow;
                existing.UpdatedBy = "SYSTEM";
            }
            else
            {
                existing = new ProfitSharingDistribution
                {
                    CompanyId = dto.CompanyId,
                    FiscalYear = dto.FiscalYear,
                    EmployeeId = dto.EmployeeId,
                    EmployeeFullName = dto.EmployeeFullName,
                    DaysWorkedInYear = dto.DaysWorkedInYear,
                    AnnualWagesEarned = dto.AnnualWagesEarned,
                    AmountByDaysWorked = amountDays,
                    AmountByWagesEarned = amountWages,
                    TotalPtuGrossAmount = grossPtu,
                    PtuCappedAmount = grossPtu,
                    ExemptPtuAmount = exemptPtu,
                    TaxablePtuAmount = taxablePtu,
                    IsrWithholdingAmount = isr,
                    NetPtuAmountToPay = netPtu,
                    Status = "CALCULADO",
                    Notes = dto.Notes ?? string.Empty
                };
                _context.ProfitSharingDistributions.Add(existing);
            }

            await _context.SaveChangesAsync(cancellationToken);

            var resultDto = new ProfitSharingDistributionResponseDto(
                existing.Id,
                existing.CompanyId,
                existing.FiscalYear,
                existing.EmployeeId,
                existing.EmployeeFullName,
                existing.DaysWorkedInYear,
                existing.AnnualWagesEarned,
                existing.AmountByDaysWorked,
                existing.AmountByWagesEarned,
                existing.TotalPtuGrossAmount,
                existing.PtuCappedAmount,
                existing.ExemptPtuAmount,
                existing.TaxablePtuAmount,
                existing.IsrWithholdingAmount,
                existing.NetPtuAmountToPay,
                existing.Status,
                existing.BankDisbursementReference,
                existing.DisbursedAtUtc,
                existing.Notes,
                existing.CreatedAtUtc
            );

            return Result<ProfitSharingDistributionResponseDto>.Success(resultDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al calcular PTU");
            return Result<ProfitSharingDistributionResponseDto>.Failure($"Error al calcular PTU: {ex.Message}");
        }
    }

    public async Task<Result<ProfitSharingDistributionResponseDto>> DisburseProfitSharingAsync(DisburseProfitSharingDto dto, int? companyId, CancellationToken cancellationToken = default)
    {
        try
        {
            int effectiveCompanyId = companyId ?? 1;
            var ptu = await _context.ProfitSharingDistributions
                .FirstOrDefaultAsync(p => p.Id == dto.PtuId && p.CompanyId == effectiveCompanyId && !p.IsDeleted, cancellationToken);

            if (ptu == null)
                return Result<ProfitSharingDistributionResponseDto>.Failure("Cálculo de PTU no encontrado.");

            ptu.Status = "DISPERSADO";
            ptu.BankDisbursementReference = dto.BankDisbursementReference;
            ptu.DisbursedAtUtc = DateTime.UtcNow;
            if (!string.IsNullOrEmpty(dto.Notes))
                ptu.Notes = $"{ptu.Notes} | {dto.Notes}".Trim();

            ptu.UpdatedAtUtc = DateTime.UtcNow;
            ptu.UpdatedBy = "TESORERIA";

            await _context.SaveChangesAsync(cancellationToken);

            var resultDto = new ProfitSharingDistributionResponseDto(
                ptu.Id,
                ptu.CompanyId,
                ptu.FiscalYear,
                ptu.EmployeeId,
                ptu.EmployeeFullName,
                ptu.DaysWorkedInYear,
                ptu.AnnualWagesEarned,
                ptu.AmountByDaysWorked,
                ptu.AmountByWagesEarned,
                ptu.TotalPtuGrossAmount,
                ptu.PtuCappedAmount,
                ptu.ExemptPtuAmount,
                ptu.TaxablePtuAmount,
                ptu.IsrWithholdingAmount,
                ptu.NetPtuAmountToPay,
                ptu.Status,
                ptu.BankDisbursementReference,
                ptu.DisbursedAtUtc,
                ptu.Notes,
                ptu.CreatedAtUtc
            );

            return Result<ProfitSharingDistributionResponseDto>.Success(resultDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al dispersar PTU");
            return Result<ProfitSharingDistributionResponseDto>.Failure($"Error al dispersar PTU: {ex.Message}");
        }
    }
}
