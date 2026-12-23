using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.PayrollCompensation.DTOs;
using Vortex.Application.Features.PayrollCompensation.Services;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class PayrollCompensationService
{
    public async Task<PagedResult<PayrollScheduledDeductionDto>> GetScheduledDeductionsAsync(int companyId, int page, int pageSize, CancellationToken ct = default)
    {
        var query = _context.PayrollScheduledDeductions
            .AsNoTracking()
            .Where(d => d.CompanyId == companyId)
            .OrderBy(d => d.PriorityOrder)
            .ThenByDescending(d => d.Id);

        var total = await query.CountAsync(ct);
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(d => new PayrollScheduledDeductionDto(
                d.Id,
                d.CompanyId,
                d.DeductionCode,
                d.EmployeeId,
                d.EmployeeNumber,
                d.EmployeeName,
                d.DeductionType.ToString(),
                d.Description,
                d.TotalDebtAmount,
                d.BalanceRemaining,
                d.ScheduledPeriodAmount,
                d.Frequency,
                d.TotalPeriods,
                d.PeriodsPaid,
                d.IsActive,
                d.PriorityOrder,
                d.StartDate,
                d.EndDate
            ))
            .ToListAsync(ct);

        return PagedResult<PayrollScheduledDeductionDto>.Create(items, total, page, pageSize);
    }

    public async Task<Result<PayrollScheduledDeductionDto>> UpdateDeductionBalanceAsync(int companyId, UpdateDeductionBalanceRequest request, CancellationToken ct = default)
    {
        try
        {
            var deduction = await _context.PayrollScheduledDeductions
                .FirstOrDefaultAsync(d => d.Id == request.DeductionId && d.CompanyId == companyId, ct);

            if (deduction == null)
            {
                return Result<PayrollScheduledDeductionDto>.Failure($"No se localizó la deducción #{request.DeductionId}.");
            }

            deduction.BalanceRemaining = request.NewBalance;
            deduction.ScheduledPeriodAmount = request.ScheduledPeriodAmount;
            if (deduction.BalanceRemaining <= 0m)
            {
                deduction.IsActive = false;
                deduction.EndDate = DateTime.UtcNow;
            }
            deduction.UpdatedAtUtc = DateTime.UtcNow;

            await _context.SaveChangesAsync(ct);

            var dto = new PayrollScheduledDeductionDto(
                deduction.Id,
                deduction.CompanyId,
                deduction.DeductionCode,
                deduction.EmployeeId,
                deduction.EmployeeNumber,
                deduction.EmployeeName,
                deduction.DeductionType.ToString(),
                deduction.Description,
                deduction.TotalDebtAmount,
                deduction.BalanceRemaining,
                deduction.ScheduledPeriodAmount,
                deduction.Frequency,
                deduction.TotalPeriods,
                deduction.PeriodsPaid,
                deduction.IsActive,
                deduction.PriorityOrder,
                deduction.StartDate,
                deduction.EndDate
            );

            return Result<PayrollScheduledDeductionDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error actualizando saldo de deducción #{DeductionId}", request.DeductionId);
            return Result<PayrollScheduledDeductionDto>.Failure("No se pudo actualizar la deducción programada.");
        }
    }

    public async Task<PagedResult<ChildSupportAlimonyRetentionDto>> GetAlimonyRetentionsAsync(int companyId, int page, int pageSize, CancellationToken ct = default)
    {
        var query = _context.ChildSupportAlimonyRetentions
            .AsNoTracking()
            .Where(a => a.CompanyId == companyId)
            .OrderByDescending(a => a.Id);

        var total = await query.CountAsync(ct);
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(a => new ChildSupportAlimonyRetentionDto(
                a.Id,
                a.CompanyId,
                a.RetentionFolio,
                a.EmployeeId,
                a.EmployeeNumber,
                a.EmployeeName,
                a.JudicialCourtNumber,
                a.CourtCaseNumber,
                a.BeneficiaryName,
                a.BeneficiaryRfc,
                a.BeneficiaryBankName,
                a.BeneficiaryClabe,
                a.RetentionType.ToString(),
                a.PercentageOrAmount,
                a.DeductFromAnnualBonus,
                a.DeductFromSeverance,
                a.IsActive
            ))
            .ToListAsync(ct);

        return PagedResult<ChildSupportAlimonyRetentionDto>.Create(items, total, page, pageSize);
    }

    public async Task<Result<ChildSupportAlimonyRetentionDto>> CreateAlimonyRetentionAsync(int companyId, CreateAlimonyRetentionRequest request, CancellationToken ct = default)
    {
        try
        {
            var folio = $"PEN-{DateTime.UtcNow:yyyyMMdd}-{request.EmployeeNumber}";

            var retention = new ChildSupportAlimonyRetention
            {
                CompanyId = companyId,
                RetentionFolio = folio,
                EmployeeId = request.EmployeeId,
                EmployeeNumber = request.EmployeeNumber,
                EmployeeName = request.EmployeeName,
                JudicialCourtNumber = request.JudicialCourtNumber,
                CourtCaseNumber = request.CourtCaseNumber,
                BeneficiaryName = request.BeneficiaryName,
                BeneficiaryRfc = request.BeneficiaryRfc,
                BeneficiaryBankName = request.BeneficiaryBankName,
                BeneficiaryClabe = request.BeneficiaryClabe,
                RetentionType = request.RetentionType,
                PercentageOrAmount = request.PercentageOrAmount,
                DeductFromAnnualBonus = request.DeductFromAnnualBonus,
                DeductFromSeverance = request.DeductFromSeverance,
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "VORTEX_ALIMONY"
            };

            _context.ChildSupportAlimonyRetentions.Add(retention);
            await _context.SaveChangesAsync(ct);

            var dto = new ChildSupportAlimonyRetentionDto(
                retention.Id,
                retention.CompanyId,
                retention.RetentionFolio,
                retention.EmployeeId,
                retention.EmployeeNumber,
                retention.EmployeeName,
                retention.JudicialCourtNumber,
                retention.CourtCaseNumber,
                retention.BeneficiaryName,
                retention.BeneficiaryRfc,
                retention.BeneficiaryBankName,
                retention.BeneficiaryClabe,
                retention.RetentionType.ToString(),
                retention.PercentageOrAmount,
                retention.DeductFromAnnualBonus,
                retention.DeductFromSeverance,
                retention.IsActive
            );

            return Result<ChildSupportAlimonyRetentionDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error registrando pensión alimenticia para colaborador {EmpNum}", request.EmployeeNumber);
            return Result<ChildSupportAlimonyRetentionDto>.Failure("No fue posible registrar la retención judicial de pensión alimenticia.");
        }
    }

    public async Task<PagedResult<FonacotRetentionCreditDto>> GetFonacotCreditsAsync(int companyId, int page, int pageSize, CancellationToken ct = default)
    {
        var query = _context.PayrollFonacotCredits
            .AsNoTracking()
            .Where(f => f.CompanyId == companyId)
            .OrderByDescending(f => f.Id);

        var total = await query.CountAsync(ct);
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(f => new FonacotRetentionCreditDto(
                f.Id,
                f.CompanyId,
                f.LayoutBatchNumber,
                f.CreditNumber,
                f.FonacotWorkerId,
                f.Rfc,
                f.EmployeeName,
                f.EmployeeId,
                f.MonthlyRetentionFee,
                f.RealWithheldFee,
                f.TermMonths,
                f.InstallmentsPaid,
                f.TotalDebt,
                f.TotalPaid,
                f.Status.ToString()
            ))
            .ToListAsync(ct);

        return PagedResult<FonacotRetentionCreditDto>.Create(items, total, page, pageSize);
    }

    public async Task<Result<int>> ImportFonacotLayoutAsync(int companyId, ImportFonacotLayoutRequest request, CancellationToken ct = default)
    {
        try
        {
            int imported = 0;
            foreach (var item in request.Items)
            {
                var credit = new PayrollFonacotCredit
                {
                    CompanyId = companyId,
                    LayoutBatchNumber = request.LayoutBatchNumber,
                    CreditNumber = item.CreditNumber,
                    FonacotWorkerId = item.FonacotWorkerId,
                    Rfc = item.Rfc,
                    EmployeeName = item.EmployeeName,
                    EmployeeId = item.EmployeeId,
                    MonthlyRetentionFee = item.MonthlyRetentionFee,
                    RealWithheldFee = item.MonthlyRetentionFee,
                    TermMonths = item.TermMonths,
                    InstallmentsPaid = item.InstallmentsPaid,
                    TotalDebt = item.TotalDebt,
                    TotalPaid = Math.Round(item.MonthlyRetentionFee * item.InstallmentsPaid, 2),
                    Status = FonacotCreditStatus.Active,
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = "VORTEX_FONACOT"
                };

                _context.PayrollFonacotCredits.Add(credit);
                imported++;
            }

            await _context.SaveChangesAsync(ct);
            return Result<int>.Success(imported);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error importando layout de FONACOT lote {BatchNum}", request.LayoutBatchNumber);
            return Result<int>.Failure("Ocurrió un error al procesar el layout de retenciones FONACOT.");
        }
    }

    public async Task<PagedResult<SeniorityBenefitMatrixDto>> GetSeniorityMatrixAsync(int companyId, CancellationToken ct = default)
    {
        var existing = await _context.SeniorityBenefitMatrices
            .AsNoTracking()
            .Where(m => m.CompanyId == companyId)
            .OrderBy(m => m.SeniorityYears)
            .ToListAsync(ct);

        if (!existing.Any())
        {
            var defaults = new[]
            {
                (Years: 1, Vac: 12, Prem: 0.25m, Bonus: 15, Factor: 1.0493m),
                (Years: 2, Vac: 14, Prem: 0.25m, Bonus: 15, Factor: 1.0507m),
                (Years: 3, Vac: 16, Prem: 0.25m, Bonus: 15, Factor: 1.0521m),
                (Years: 4, Vac: 18, Prem: 0.25m, Bonus: 15, Factor: 1.0534m),
                (Years: 5, Vac: 20, Prem: 0.25m, Bonus: 15, Factor: 1.0548m),
                (Years: 6, Vac: 22, Prem: 0.25m, Bonus: 15, Factor: 1.0562m),
                (Years: 7, Vac: 22, Prem: 0.25m, Bonus: 15, Factor: 1.0562m),
                (Years: 8, Vac: 22, Prem: 0.25m, Bonus: 15, Factor: 1.0562m),
                (Years: 9, Vac: 22, Prem: 0.25m, Bonus: 15, Factor: 1.0562m),
                (Years: 10, Vac: 22, Prem: 0.25m, Bonus: 15, Factor: 1.0562m)
            };

            foreach (var d in defaults)
            {
                _context.SeniorityBenefitMatrices.Add(new SeniorityBenefitMatrix
                {
                    CompanyId = companyId,
                    SeniorityYears = d.Years,
                    VacationDays = d.Vac,
                    VacationPremiumPercentage = d.Prem,
                    BonusDays = d.Bonus,
                    IntegrationFactor = d.Factor,
                    EffectiveDateFrom = new DateTime(2023, 1, 1),
                    IsProgressive = true,
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = "LFT_REFORMA"
                });
            }

            await _context.SaveChangesAsync(ct);

            existing = await _context.SeniorityBenefitMatrices
                .AsNoTracking()
                .Where(m => m.CompanyId == companyId)
                .OrderBy(m => m.SeniorityYears)
                .ToListAsync(ct);
        }

        var dtos = existing.Select(m => new SeniorityBenefitMatrixDto(
            m.Id,
            m.CompanyId,
            m.SeniorityYears,
            m.VacationDays,
            m.VacationPremiumPercentage,
            m.BonusDays,
            m.IntegrationFactor,
            m.EffectiveDateFrom,
            m.EffectiveDateTo,
            m.IsProgressive
        )).ToList();

        return PagedResult<SeniorityBenefitMatrixDto>.Create(dtos, dtos.Count, 1, 100);
    }
}
