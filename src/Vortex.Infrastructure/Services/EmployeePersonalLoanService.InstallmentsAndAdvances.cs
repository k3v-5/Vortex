using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Common.Results;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class EmployeePersonalLoanService
{
    public async Task<Result<List<PersonalLoanInstallmentDto>>> GetLoanInstallmentsAsync(int loanId, CancellationToken ct = default)
    {
        try
        {
            var items = await _dbContext.PersonalLoanInstallments
                .Where(i => i.EmployeePersonalLoanId == loanId)
                .OrderBy(i => i.InstallmentNumber)
                .Select(i => new PersonalLoanInstallmentDto(
                    i.Id,
                    i.CompanyId,
                    i.EmployeePersonalLoanId,
                    i.InstallmentNumber,
                    i.DueDateUtc,
                    i.PrincipalAmount,
                    i.InterestAmount,
                    i.TotalInstallmentAmount,
                    i.AmountPaid,
                    i.RemainingBalance,
                    i.PaymentDateUtc,
                    i.PayrollFolio,
                    i.Status,
                    i.Notes
                ))
                .ToListAsync(ct);

            return Result<List<PersonalLoanInstallmentDto>>.Success(items);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar parcialidades del préstamo {LoanId}", loanId);
            return Result<List<PersonalLoanInstallmentDto>>.Failure($"Error al consultar parcialidades: {ex.Message}");
        }
    }

    public async Task<Result<PersonalLoanInstallmentDto>> CreateInstallmentPaymentAsync(RecordInstallmentPaymentDto dto, CancellationToken ct = default)
    {
        try
        {
            var installment = await _dbContext.PersonalLoanInstallments.FindAsync(new object[] { dto.InstallmentId }, ct);
            if (installment == null)
                return Result<PersonalLoanInstallmentDto>.Failure($"No se encontró la parcialidad con ID {dto.InstallmentId}.");

            var loan = await _dbContext.EmployeePersonalLoans.FindAsync(new object[] { installment.EmployeePersonalLoanId }, ct);
            if (loan == null)
                return Result<PersonalLoanInstallmentDto>.Failure("No se encontró el préstamo principal asociado.");

            installment.AmountPaid += dto.PaymentAmount;
            installment.RemainingBalance = Math.Max(0.0m, installment.TotalInstallmentAmount - installment.AmountPaid);
            installment.PaymentDateUtc = DateTime.UtcNow;
            installment.PayrollFolio = dto.PayrollFolio?.Trim();
            installment.Notes = dto.Notes?.Trim();
            installment.UpdatedBy = dto.RecordedBy;
            installment.UpdatedAtUtc = DateTime.UtcNow;

            if (installment.RemainingBalance <= 0)
            {
                installment.Status = InstallmentStatus.Pagado;
            }

            loan.TotalAmountRepaid += dto.PaymentAmount;
            loan.OutstandingBalance = Math.Max(0.0m, loan.TotalAmountPayable - loan.TotalAmountRepaid);
            loan.UpdatedAtUtc = DateTime.UtcNow;
            loan.UpdatedBy = dto.RecordedBy;

            if (loan.OutstandingBalance <= 0)
            {
                loan.Status = PersonalLoanStatus.Liquidado;
            }

            await _dbContext.SaveChangesAsync(ct);

            return Result<PersonalLoanInstallmentDto>.Success(new PersonalLoanInstallmentDto(
                installment.Id,
                installment.CompanyId,
                installment.EmployeePersonalLoanId,
                installment.InstallmentNumber,
                installment.DueDateUtc,
                installment.PrincipalAmount,
                installment.InterestAmount,
                installment.TotalInstallmentAmount,
                installment.AmountPaid,
                installment.RemainingBalance,
                installment.PaymentDateUtc,
                installment.PayrollFolio,
                installment.Status,
                installment.Notes
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar abono en parcialidad {InstallmentId}", dto.InstallmentId);
            return Result<PersonalLoanInstallmentDto>.Failure($"Error al registrar abono: {ex.Message}");
        }
    }

    public async Task<Result<List<EmployeeSalaryAdvanceDto>>> GetSalaryAdvancesAsync(int companyId, string? status = null, int? employeeId = null, CancellationToken ct = default)
    {
        try
        {
            var query = _dbContext.EmployeeSalaryAdvances.Where(a => a.CompanyId == companyId);

            if (!string.IsNullOrEmpty(status) && Enum.TryParse<SalaryAdvanceStatus>(status, true, out var parsedStatus))
            {
                query = query.Where(a => a.Status == parsedStatus);
            }

            if (employeeId.HasValue && employeeId.Value > 0)
            {
                query = query.Where(a => a.EmployeeId == employeeId.Value);
            }

            var items = await query
                .OrderByDescending(a => a.AdvanceDateUtc)
                .Select(a => new EmployeeSalaryAdvanceDto(
                    a.Id,
                    a.CompanyId,
                    a.Folio,
                    a.EmployeeId,
                    a.EmployeeFullName,
                    a.EmployeePosition,
                    a.AdvanceDateUtc,
                    a.AdvanceAmount,
                    a.AdvanceType,
                    a.Reason,
                    a.ScheduledDeductionPayrollDateUtc,
                    a.Status,
                    a.AuthorizedBy,
                    a.AuthorizedAtUtc,
                    a.PayrollDeductionFolio,
                    a.DigitalSignatureHash,
                    a.RejectionReason
                ))
                .ToListAsync(ct);

            return Result<List<EmployeeSalaryAdvanceDto>>.Success(items);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar anticipos de sueldo para la empresa {CompanyId}", companyId);
            return Result<List<EmployeeSalaryAdvanceDto>>.Failure($"Error al consultar anticipos: {ex.Message}");
        }
    }

    public async Task<Result<EmployeeSalaryAdvanceDto>> CreateSalaryAdvanceAsync(CreateSalaryAdvanceDto dto, CancellationToken ct = default)
    {
        try
        {
            var policy = _policyProvider.GetPolicy<IPersonalLoanPolicy>(dto.CompanyId);
            decimal maxAdvance = policy.GetMaxSalaryAdvanceAmount(dto.EmployeeDailySalary);

            if (dto.AdvanceAmount > maxAdvance)
            {
                return Result<EmployeeSalaryAdvanceDto>.Failure(
                    $"El monto de anticipo solicitado (${dto.AdvanceAmount:N2}) supera el límite de política (${maxAdvance:N2}) equivalente a los días de salario permitidos.");
            }

            int year = DateTime.UtcNow.Year;
            int nextNumber = await _dbContext.EmployeeSalaryAdvances
                .CountAsync(a => a.CompanyId == dto.CompanyId && a.AdvanceDateUtc.Year == year, ct) + 1;
            string folio = $"ANT-{year}-{nextNumber:D5}";

            var advance = new EmployeeSalaryAdvance
            {
                CompanyId = dto.CompanyId,
                Folio = folio,
                EmployeeId = dto.EmployeeId,
                EmployeeFullName = dto.EmployeeFullName.Trim(),
                EmployeePosition = dto.EmployeePosition.Trim(),
                AdvanceDateUtc = DateTime.UtcNow,
                AdvanceAmount = dto.AdvanceAmount,
                AdvanceType = dto.AdvanceType.Trim(),
                Reason = dto.Reason.Trim(),
                ScheduledDeductionPayrollDateUtc = dto.ScheduledDeductionPayrollDateUtc,
                Status = SalaryAdvanceStatus.Solicitado,
                CreatedBy = dto.CreatedBy
            };

            _dbContext.EmployeeSalaryAdvances.Add(advance);
            await _dbContext.SaveChangesAsync(ct);

            return Result<EmployeeSalaryAdvanceDto>.Success(new EmployeeSalaryAdvanceDto(
                advance.Id,
                advance.CompanyId,
                advance.Folio,
                advance.EmployeeId,
                advance.EmployeeFullName,
                advance.EmployeePosition,
                advance.AdvanceDateUtc,
                advance.AdvanceAmount,
                advance.AdvanceType,
                advance.Reason,
                advance.ScheduledDeductionPayrollDateUtc,
                advance.Status,
                advance.AuthorizedBy,
                advance.AuthorizedAtUtc,
                advance.PayrollDeductionFolio,
                advance.DigitalSignatureHash,
                advance.RejectionReason
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar anticipo de sueldo para colaborador {EmployeeId}", dto.EmployeeId);
            return Result<EmployeeSalaryAdvanceDto>.Failure($"Error al registrar anticipo: {ex.Message}");
        }
    }

    public async Task<Result<EmployeeSalaryAdvanceDto>> ApproveSalaryAdvanceAsync(ApproveSalaryAdvanceDto dto, CancellationToken ct = default)
    {
        try
        {
            var advance = await _dbContext.EmployeeSalaryAdvances.FindAsync(new object[] { dto.AdvanceId }, ct);
            if (advance == null)
                return Result<EmployeeSalaryAdvanceDto>.Failure($"No se encontró el anticipo con ID {dto.AdvanceId}.");

            advance.Status = SalaryAdvanceStatus.Autorizado;
            advance.AuthorizedBy = dto.ApproverUserId.Trim();
            advance.AuthorizedAtUtc = DateTime.UtcNow;
            advance.DigitalSignatureHash = GenerateHash(
                $"{advance.Folio}|{advance.EmployeeId}|{advance.AdvanceAmount}|{DateTime.UtcNow:O}|{dto.ApproverUserId}");
            advance.UpdatedAtUtc = DateTime.UtcNow;
            advance.UpdatedBy = dto.ApproverUserId;

            await _dbContext.SaveChangesAsync(ct);

            return Result<EmployeeSalaryAdvanceDto>.Success(new EmployeeSalaryAdvanceDto(
                advance.Id,
                advance.CompanyId,
                advance.Folio,
                advance.EmployeeId,
                advance.EmployeeFullName,
                advance.EmployeePosition,
                advance.AdvanceDateUtc,
                advance.AdvanceAmount,
                advance.AdvanceType,
                advance.Reason,
                advance.ScheduledDeductionPayrollDateUtc,
                advance.Status,
                advance.AuthorizedBy,
                advance.AuthorizedAtUtc,
                advance.PayrollDeductionFolio,
                advance.DigitalSignatureHash,
                advance.RejectionReason
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al autorizar anticipo {AdvanceId}", dto.AdvanceId);
            return Result<EmployeeSalaryAdvanceDto>.Failure($"Error al autorizar anticipo: {ex.Message}");
        }
    }

    public async Task<Result<EmployeeSalaryAdvanceDto>> RejectSalaryAdvanceAsync(RejectSalaryAdvanceDto dto, CancellationToken ct = default)
    {
        try
        {
            var advance = await _dbContext.EmployeeSalaryAdvances.FindAsync(new object[] { dto.AdvanceId }, ct);
            if (advance == null)
                return Result<EmployeeSalaryAdvanceDto>.Failure($"No se encontró el anticipo con ID {dto.AdvanceId}.");

            advance.Status = SalaryAdvanceStatus.Rechazado;
            advance.RejectionReason = dto.RejectionReason.Trim();
            advance.UpdatedAtUtc = DateTime.UtcNow;
            advance.UpdatedBy = dto.RejectorUserId;

            await _dbContext.SaveChangesAsync(ct);

            return Result<EmployeeSalaryAdvanceDto>.Success(new EmployeeSalaryAdvanceDto(
                advance.Id,
                advance.CompanyId,
                advance.Folio,
                advance.EmployeeId,
                advance.EmployeeFullName,
                advance.EmployeePosition,
                advance.AdvanceDateUtc,
                advance.AdvanceAmount,
                advance.AdvanceType,
                advance.Reason,
                advance.ScheduledDeductionPayrollDateUtc,
                advance.Status,
                advance.AuthorizedBy,
                advance.AuthorizedAtUtc,
                advance.PayrollDeductionFolio,
                advance.DigitalSignatureHash,
                advance.RejectionReason
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al rechazar anticipo {AdvanceId}", dto.AdvanceId);
            return Result<EmployeeSalaryAdvanceDto>.Failure($"Error al rechazar anticipo: {ex.Message}");
        }
    }
}
