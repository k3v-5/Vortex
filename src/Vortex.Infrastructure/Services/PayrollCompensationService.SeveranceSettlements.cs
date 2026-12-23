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
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class PayrollCompensationService
{
    public async Task<PagedResult<EmploymentSeveranceSettlementDto>> GetSeveranceSettlementsAsync(int companyId, int page, int pageSize, CancellationToken ct = default)
    {
        var query = _context.EmploymentSeveranceSettlements
            .AsNoTracking()
            .Where(s => s.CompanyId == companyId)
            .OrderByDescending(s => s.TerminationDate)
            .ThenByDescending(s => s.Id);

        var total = await query.CountAsync(ct);
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(s => new EmploymentSeveranceSettlementDto(
                s.Id,
                s.CompanyId,
                s.SettlementFolio,
                s.EmployeeId,
                s.EmployeeNumber,
                s.EmployeeName,
                s.Department,
                s.JobTitle,
                s.HireDate,
                s.TerminationDate,
                s.Reason.ToString(),
                s.BaseDailySalary,
                s.IntegratedDailySalary,
                s.SeniorityYears,
                s.SeniorityDays,
                s.ProportionalBonusAmount,
                s.ProportionalVacationAmount,
                s.ProportionalVacationPremiumAmount,
                s.ConstitutionalIndemnityAmount,
                s.SeniorityPremiumAmount,
                s.TwentyDaysPerYearAmount,
                s.OtherPerceptionsAmount,
                s.TotalGrossAmount,
                s.TaxableAmount,
                s.ExemptAmount,
                s.IsrSettlementWithheld,
                s.LoansOrDamagesDeduction,
                s.TotalDeductionsAmount,
                s.NetPayableAmount,
                s.PaymentDate,
                s.BankDispersalReference,
                s.Status.ToString(),
                s.LegalRatificationAuthority,
                s.RatificationActNumber,
                s.HasRatificationAct,
                s.Notes
            ))
            .ToListAsync(ct);

        return PagedResult<EmploymentSeveranceSettlementDto>.Create(items, total, page, pageSize);
    }

    public async Task<Result<EmploymentSeveranceSettlementDto>> CalculateSeveranceSettlementAsync(int companyId, CalculateSeveranceRequest request, CancellationToken ct = default)
    {
        try
        {
            var policy = _policyProvider.GetPolicy<IPayrollCompensationPolicy>(companyId);

            var totalDays = (request.TerminationDate - request.HireDate).Days;
            if (totalDays < 0) totalDays = 0;
            decimal seniorityYears = Math.Round((decimal)totalDays / 365m, 2);

            var dayOfYear = request.TerminationDate.DayOfYear;
            decimal bonusProp = Math.Round(request.BaseDailySalary * 15m * (dayOfYear / 365m), 2);
            decimal vacationDays = 12m; 
            decimal vacationProp = Math.Round(request.BaseDailySalary * vacationDays * (dayOfYear / 365m), 2);
            decimal vacationPremiumProp = Math.Round(vacationProp * 0.25m, 2);

            var umaDaily = await StatutoryReferenceResolver.ResolveUmaDailyAsync(_context, companyId, request.TerminationDate.Year, ct);
            var minWage = await StatutoryReferenceResolver.ResolveMinimumWageGeneralAsync(_context, companyId, request.TerminationDate.Year, ct);
            var effectiveMinWage = minWage > 0m ? minWage : request.BaseDailySalary;

            var (ninetyDays, twentyDays) = policy.CalculateSeveranceIndemnities(request.IntegratedDailySalary, seniorityYears, request.Reason);
            decimal seniorityPremium = policy.CalculateSeniorityPremium(request.BaseDailySalary, seniorityYears, effectiveMinWage, request.Reason);

            decimal gross = bonusProp + vacationProp + vacationPremiumProp + ninetyDays + twentyDays + seniorityPremium;
            decimal exempt = Math.Min(gross, umaDaily * 30m);
            decimal taxable = Math.Max(0m, gross - exempt);
            decimal isr = Math.Round(taxable * 0.20m, 2);

            decimal totalDeductions = request.LoansOrDamagesDeduction + isr;
            decimal net = Math.Max(0m, gross - totalDeductions);

            var folio = $"FIN-{DateTime.UtcNow:yyyyMMdd}-{request.EmployeeNumber}";

            var settlement = new EmploymentSeveranceSettlement
            {
                CompanyId = companyId,
                SettlementFolio = folio,
                EmployeeId = request.EmployeeId,
                EmployeeNumber = request.EmployeeNumber,
                EmployeeName = request.EmployeeName,
                Department = request.Department,
                JobTitle = request.JobTitle,
                HireDate = request.HireDate,
                TerminationDate = request.TerminationDate,
                Reason = request.Reason,
                BaseDailySalary = request.BaseDailySalary,
                IntegratedDailySalary = request.IntegratedDailySalary,
                SeniorityYears = seniorityYears,
                SeniorityDays = totalDays,
                ProportionalBonusAmount = bonusProp,
                ProportionalVacationAmount = vacationProp,
                ProportionalVacationPremiumAmount = vacationPremiumProp,
                ConstitutionalIndemnityAmount = ninetyDays,
                TwentyDaysPerYearAmount = twentyDays,
                SeniorityPremiumAmount = seniorityPremium,
                OtherPerceptionsAmount = 0m,
                TotalGrossAmount = gross,
                TaxableAmount = taxable,
                ExemptAmount = exempt,
                IsrSettlementWithheld = isr,
                LoansOrDamagesDeduction = request.LoansOrDamagesDeduction,
                TotalDeductionsAmount = totalDeductions,
                NetPayableAmount = net,
                Status = SettlementStatus.Calculated,
                Notes = request.Notes,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "VORTEX_SEVERANCE"
            };

            _context.EmploymentSeveranceSettlements.Add(settlement);
            await _context.SaveChangesAsync(ct);

            var dto = new EmploymentSeveranceSettlementDto(
                settlement.Id,
                settlement.CompanyId,
                settlement.SettlementFolio,
                settlement.EmployeeId,
                settlement.EmployeeNumber,
                settlement.EmployeeName,
                settlement.Department,
                settlement.JobTitle,
                settlement.HireDate,
                settlement.TerminationDate,
                settlement.Reason.ToString(),
                settlement.BaseDailySalary,
                settlement.IntegratedDailySalary,
                settlement.SeniorityYears,
                settlement.SeniorityDays,
                settlement.ProportionalBonusAmount,
                settlement.ProportionalVacationAmount,
                settlement.ProportionalVacationPremiumAmount,
                settlement.ConstitutionalIndemnityAmount,
                settlement.SeniorityPremiumAmount,
                settlement.TwentyDaysPerYearAmount,
                settlement.OtherPerceptionsAmount,
                settlement.TotalGrossAmount,
                settlement.TaxableAmount,
                settlement.ExemptAmount,
                settlement.IsrSettlementWithheld,
                settlement.LoansOrDamagesDeduction,
                settlement.TotalDeductionsAmount,
                settlement.NetPayableAmount,
                settlement.PaymentDate,
                settlement.BankDispersalReference,
                settlement.Status.ToString(),
                settlement.LegalRatificationAuthority,
                settlement.RatificationActNumber,
                settlement.HasRatificationAct,
                settlement.Notes
            );

            return Result<EmploymentSeveranceSettlementDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calculando finiquito para colaborador {EmpNum}", request.EmployeeNumber);
            return Result<EmploymentSeveranceSettlementDto>.Failure("No se pudo procesar el cálculo del finiquito laboral.");
        }
    }

    public async Task<Result<EmploymentSeveranceSettlementDto>> ApproveSeveranceSettlementAsync(int companyId, ApproveSeveranceRequest request, CancellationToken ct = default)
    {
        try
        {
            var settlement = await _context.EmploymentSeveranceSettlements
                .FirstOrDefaultAsync(s => s.Id == request.SettlementId && s.CompanyId == companyId, ct);

            if (settlement == null)
            {
                return Result<EmploymentSeveranceSettlementDto>.Failure($"No se localizó el finiquito #{request.SettlementId}.");
            }

            var policy = _policyProvider.GetPolicy<IPayrollCompensationPolicy>(companyId);
            bool allowWithoutAct = policy.AllowDispersalWithoutRatificationAct(settlement.NetPayableAmount);

            if (!allowWithoutAct && string.IsNullOrWhiteSpace(request.RatificationActNumber))
            {
                return Result<EmploymentSeveranceSettlementDto>.Failure(
                    $"Por política corporativa, finiquitos con importe superior al umbral requieren acta formal de ratificación ante el Centro de Conciliación/Tribunal Laboral.");
            }

            settlement.Status = SettlementStatus.LegalApproved;
            settlement.LegalRatificationAuthority = request.LegalAuthority ?? "Centro de Conciliación Laboral";
            settlement.RatificationActNumber = request.RatificationActNumber;
            settlement.HasRatificationAct = !string.IsNullOrWhiteSpace(request.RatificationActNumber);
            settlement.UpdatedAtUtc = DateTime.UtcNow;
            settlement.UpdatedBy = request.ApprovedBy;

            await _context.SaveChangesAsync(ct);

            var dto = new EmploymentSeveranceSettlementDto(
                settlement.Id,
                settlement.CompanyId,
                settlement.SettlementFolio,
                settlement.EmployeeId,
                settlement.EmployeeNumber,
                settlement.EmployeeName,
                settlement.Department,
                settlement.JobTitle,
                settlement.HireDate,
                settlement.TerminationDate,
                settlement.Reason.ToString(),
                settlement.BaseDailySalary,
                settlement.IntegratedDailySalary,
                settlement.SeniorityYears,
                settlement.SeniorityDays,
                settlement.ProportionalBonusAmount,
                settlement.ProportionalVacationAmount,
                settlement.ProportionalVacationPremiumAmount,
                settlement.ConstitutionalIndemnityAmount,
                settlement.SeniorityPremiumAmount,
                settlement.TwentyDaysPerYearAmount,
                settlement.OtherPerceptionsAmount,
                settlement.TotalGrossAmount,
                settlement.TaxableAmount,
                settlement.ExemptAmount,
                settlement.IsrSettlementWithheld,
                settlement.LoansOrDamagesDeduction,
                settlement.TotalDeductionsAmount,
                settlement.NetPayableAmount,
                settlement.PaymentDate,
                settlement.BankDispersalReference,
                settlement.Status.ToString(),
                settlement.LegalRatificationAuthority,
                settlement.RatificationActNumber,
                settlement.HasRatificationAct,
                settlement.Notes
            );

            return Result<EmploymentSeveranceSettlementDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error aprobando finiquito #{SettlementId}", request.SettlementId);
            return Result<EmploymentSeveranceSettlementDto>.Failure("Ocurrió un error al aprobar el finiquito.");
        }
    }

    public async Task<Result<EmploymentSeveranceSettlementDto>> DisperseSeveranceSettlementAsync(int companyId, DisperseSeveranceRequest request, CancellationToken ct = default)
    {
        try
        {
            var settlement = await _context.EmploymentSeveranceSettlements
                .FirstOrDefaultAsync(s => s.Id == request.SettlementId && s.CompanyId == companyId, ct);

            if (settlement == null)
            {
                return Result<EmploymentSeveranceSettlementDto>.Failure($"No se localizó el finiquito #{request.SettlementId}.");
            }

            if (settlement.Status != SettlementStatus.LegalApproved)
            {
                return Result<EmploymentSeveranceSettlementDto>.Failure("El finiquito debe encontrarse en estado aprobado legalmente antes de emitir la dispersión bancaria.");
            }

            settlement.Status = SettlementStatus.Dispersed;
            settlement.PaymentDate = DateTime.UtcNow;
            settlement.BankDispersalReference = request.BankDispersalReference;
            settlement.UpdatedAtUtc = DateTime.UtcNow;

            await _context.SaveChangesAsync(ct);

            var dto = new EmploymentSeveranceSettlementDto(
                settlement.Id,
                settlement.CompanyId,
                settlement.SettlementFolio,
                settlement.EmployeeId,
                settlement.EmployeeNumber,
                settlement.EmployeeName,
                settlement.Department,
                settlement.JobTitle,
                settlement.HireDate,
                settlement.TerminationDate,
                settlement.Reason.ToString(),
                settlement.BaseDailySalary,
                settlement.IntegratedDailySalary,
                settlement.SeniorityYears,
                settlement.SeniorityDays,
                settlement.ProportionalBonusAmount,
                settlement.ProportionalVacationAmount,
                settlement.ProportionalVacationPremiumAmount,
                settlement.ConstitutionalIndemnityAmount,
                settlement.SeniorityPremiumAmount,
                settlement.TwentyDaysPerYearAmount,
                settlement.OtherPerceptionsAmount,
                settlement.TotalGrossAmount,
                settlement.TaxableAmount,
                settlement.ExemptAmount,
                settlement.IsrSettlementWithheld,
                settlement.LoansOrDamagesDeduction,
                settlement.TotalDeductionsAmount,
                settlement.NetPayableAmount,
                settlement.PaymentDate,
                settlement.BankDispersalReference,
                settlement.Status.ToString(),
                settlement.LegalRatificationAuthority,
                settlement.RatificationActNumber,
                settlement.HasRatificationAct,
                settlement.Notes
            );

            return Result<EmploymentSeveranceSettlementDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error dispersando finiquito #{SettlementId}", request.SettlementId);
            return Result<EmploymentSeveranceSettlementDto>.Failure("No fue posible registrar la dispersión del finiquito.");
        }
    }
}
