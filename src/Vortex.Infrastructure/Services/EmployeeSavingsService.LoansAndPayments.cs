using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using FluentValidation;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class EmployeeSavingsService
{
    public async Task<IEnumerable<SavingsLoanDto>> GetLoansAsync(int? companyId = null, int? savingsAccountId = null, string? status = null, CancellationToken cancellationToken = default)
    {
        var targetCompanyId = companyId ?? 1;
        var query = _context.SavingsLoans.AsNoTracking().Where(l => l.CompanyId == targetCompanyId);

        if (savingsAccountId.HasValue)
        {
            query = query.Where(l => l.SavingsAccountId == savingsAccountId.Value);
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(l => l.Status == status);
        }

        var list = await query.OrderByDescending(l => l.LoanDateUtc).ToListAsync(cancellationToken);
        return list.Select(MapToLoanDto);
    }

    public async Task<SavingsLoanDto?> GetLoanByIdAsync(int id, int? companyId = null, CancellationToken cancellationToken = default)
    {
        var targetCompanyId = companyId ?? 1;
        var loan = await _context.SavingsLoans.AsNoTracking()
            .FirstOrDefaultAsync(l => l.Id == id && l.CompanyId == targetCompanyId, cancellationToken);

        return loan != null ? MapToLoanDto(loan) : null;
    }

    public async Task<SavingsLoanDto> RequestLoanAsync(RequestSavingsLoanDto dto, int? companyId = null, CancellationToken cancellationToken = default)
    {
        await _requestLoanValidator.ValidateAndThrowAsync(dto, cancellationToken);
        var targetCompanyId = companyId ?? 1;
        var policy = _policyProvider.GetPolicy<IEmployeeSavingsPolicy>(targetCompanyId);

        var account = await _context.EmployeeSavingsAccounts
            .FirstOrDefaultAsync(a => a.Id == dto.SavingsAccountId && a.CompanyId == targetCompanyId, cancellationToken);

        if (account == null)
            throw new KeyNotFoundException($"Cuenta de ahorro #{dto.SavingsAccountId} no encontrada.");

        var maxAllowedLoan = account.TotalAccumulatedSavings * policy.GetMaxLoanRatioAgainstSavings();
        if (dto.PrincipalAmount > maxAllowedLoan)
        {
            throw new InvalidOperationException($"El monto solicitado (${dto.PrincipalAmount:N2}) supera el máximo permitido según el saldo ahorrado (${maxAllowedLoan:N2} MXN, ratio {policy.GetMaxLoanRatioAgainstSavings()}x).");
        }

        var interestRate = policy.GetAnnualLoanInterestRate();
        var months = dto.DeductionPeriodicity == "SEMANAL" ? (dto.TermInstallmentsCount / 4.0m) : (dto.TermInstallmentsCount / 2.0m);
        var totalInterest = Math.Round(dto.PrincipalAmount * (interestRate / 100.0m) * (months / 12.0m), 2);
        var totalPayable = dto.PrincipalAmount + totalInterest;
        var installmentAmount = Math.Round(totalPayable / dto.TermInstallmentsCount, 2);

        var count = await _context.SavingsLoans.CountAsync(l => l.CompanyId == targetCompanyId, cancellationToken);
        var loanFolio = $"PREST-{DateTime.UtcNow.Year}-{(count + 1):D4}";

        var entity = new SavingsLoan
        {
            CompanyId = targetCompanyId,
            LoanFolio = loanFolio,
            SavingsAccountId = dto.SavingsAccountId,
            EmployeeId = dto.EmployeeId,
            EmployeeFullName = dto.EmployeeFullName.Trim(),
            PrincipalAmount = dto.PrincipalAmount,
            InterestRatePercentage = interestRate,
            TotalInterestAmount = totalInterest,
            TotalAmountPayable = totalPayable,
            TermInstallmentsCount = dto.TermInstallmentsCount,
            InstallmentAmount = installmentAmount,
            DeductionPeriodicity = dto.DeductionPeriodicity,
            LoanType = dto.LoanType,
            LoanDateUtc = DateTime.UtcNow,
            MaturityDateUtc = DateTime.UtcNow.AddMonths((int)Math.Ceiling(months)),
            TotalAmountPaid = 0m,
            Status = "SOLICITADO",
            Notes = dto.Notes
        };

        _context.SavingsLoans.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        return MapToLoanDto(entity);
    }

    public async Task<SavingsLoanDto> AuthorizeLoanAsync(int id, AuthorizeSavingsLoanDto dto, int? companyId = null, CancellationToken cancellationToken = default)
    {
        await _authorizeLoanValidator.ValidateAndThrowAsync(dto, cancellationToken);
        var targetCompanyId = companyId ?? 1;
        var policy = _policyProvider.GetPolicy<IEmployeeSavingsPolicy>(targetCompanyId);

        var loan = await _context.SavingsLoans
            .FirstOrDefaultAsync(l => l.Id == id && l.CompanyId == targetCompanyId, cancellationToken);

        if (loan == null)
            throw new KeyNotFoundException($"Préstamo #{id} no encontrado.");

        if (dto.Decision == "RECHAZADO")
        {
            loan.Status = "RECHAZADO";
            loan.RejectionReason = dto.RejectionReason?.Trim() ?? "Rechazado por el comité de caja de ahorro.";
            await _context.SaveChangesAsync(cancellationToken);
            return MapToLoanDto(loan);
        }

        var now = DateTime.UtcNow;
        if (dto.CommitteeRole == "PRESIDENTE")
        {
            loan.PresidentApprovalUserId = dto.ApproverUserId;
            loan.PresidentApprovalDateUtc = now;
        }
        else if (dto.CommitteeRole == "TESORERO")
        {
            loan.TreasurerApprovalUserId = dto.ApproverUserId;
            loan.TreasurerApprovalDateUtc = now;
        }
        else if (dto.CommitteeRole == "COMISARIO")
        {
            loan.CommissionerApprovalUserId = dto.ApproverUserId;
            loan.CommissionerApprovalDateUtc = now;
        }

        var requiresThree = policy.RequiresThreeCommitteeSignatures(loan.PrincipalAmount);
        var hasThree = loan.PresidentApprovalDateUtc.HasValue && loan.TreasurerApprovalDateUtc.HasValue && loan.CommissionerApprovalDateUtc.HasValue;
        var hasAtLeastOne = loan.PresidentApprovalDateUtc.HasValue || loan.TreasurerApprovalDateUtc.HasValue;

        if (requiresThree)
        {
            if (hasThree)
            {
                loan.Status = "AUTORIZADO_COMITE";
            }
        }
        else
        {
            if (hasAtLeastOne)
            {
                loan.Status = "AUTORIZADO_COMITE";
            }
        }

        await _context.SaveChangesAsync(cancellationToken);
        return MapToLoanDto(loan);
    }

    public async Task<SavingsLoanDto> DisburseLoanAsync(int id, DisburseSavingsLoanDto dto, int? companyId = null, CancellationToken cancellationToken = default)
    {
        await _disburseLoanValidator.ValidateAndThrowAsync(dto, cancellationToken);
        var targetCompanyId = companyId ?? 1;

        var loan = await _context.SavingsLoans
            .FirstOrDefaultAsync(l => l.Id == id && l.CompanyId == targetCompanyId, cancellationToken);

        if (loan == null)
            throw new KeyNotFoundException($"Préstamo #{id} no encontrado.");

        if (loan.Status != "AUTORIZADO_COMITE")
            throw new InvalidOperationException($"El préstamo se encuentra en estatus '{loan.Status}', requiere estar 'AUTORIZADO_COMITE' para ser dispersado.");

        var account = await _context.EmployeeSavingsAccounts
            .FirstOrDefaultAsync(a => a.Id == loan.SavingsAccountId && a.CompanyId == targetCompanyId, cancellationToken);

        if (account == null)
            throw new KeyNotFoundException($"Cuenta de ahorro vinculada #{loan.SavingsAccountId} no encontrada.");

        loan.Status = "DISPERSADO";
        account.TotalLoansBorrowed += loan.PrincipalAmount;
        account.CurrentOutstandingLoanBalance += loan.TotalAmountPayable;

        await _context.SaveChangesAsync(cancellationToken);
        return MapToLoanDto(loan);
    }

    public async Task<IEnumerable<SavingsLoanPaymentDto>> GetLoanPaymentsAsync(int savingsLoanId, int? companyId = null, CancellationToken cancellationToken = default)
    {
        var targetCompanyId = companyId ?? 1;
        var list = await _context.SavingsLoanPayments.AsNoTracking()
            .Where(p => p.SavingsLoanId == savingsLoanId && p.CompanyId == targetCompanyId && p.Status == "APLICADO")
            .OrderByDescending(p => p.PaymentDateUtc)
            .ToListAsync(cancellationToken);

        return list.Select(MapToPaymentDto);
    }

    public async Task<SavingsLoanPaymentDto> RecordLoanPaymentAsync(RecordSavingsLoanPaymentDto dto, int? companyId = null, CancellationToken cancellationToken = default)
    {
        await _recordPaymentValidator.ValidateAndThrowAsync(dto, cancellationToken);
        var targetCompanyId = companyId ?? 1;

        var loan = await _context.SavingsLoans
            .FirstOrDefaultAsync(l => l.Id == dto.SavingsLoanId && l.CompanyId == targetCompanyId, cancellationToken);

        if (loan == null)
            throw new KeyNotFoundException($"Préstamo #{dto.SavingsLoanId} no encontrado.");

        var account = await _context.EmployeeSavingsAccounts
            .FirstOrDefaultAsync(a => a.Id == loan.SavingsAccountId && a.CompanyId == targetCompanyId, cancellationToken);

        if (account == null)
            throw new KeyNotFoundException($"Cuenta de ahorro #{loan.SavingsAccountId} no encontrada.");

        var totalPaid = dto.PrincipalAmount + dto.InterestAmount;
        loan.TotalAmountPaid += totalPaid;
        account.CurrentOutstandingLoanBalance = Math.Max(0m, account.CurrentOutstandingLoanBalance - totalPaid);

        if (loan.TotalAmountPaid >= loan.TotalAmountPayable)
        {
            loan.Status = "LIQUIDADO";
        }
        else
        {
            loan.Status = "EN_AMORTIZACION";
        }

        var count = await _context.SavingsLoanPayments.CountAsync(p => p.CompanyId == targetCompanyId, cancellationToken);
        var paymentFolio = $"ABON-{DateTime.UtcNow.Year}-{(count + 1):D4}";

        var payment = new SavingsLoanPayment
        {
            CompanyId = targetCompanyId,
            PaymentFolio = paymentFolio,
            SavingsLoanId = dto.SavingsLoanId,
            PrincipalAmount = dto.PrincipalAmount,
            InterestAmount = dto.InterestAmount,
            TotalPaymentAmount = totalPaid,
            PaymentDateUtc = DateTime.UtcNow,
            PaymentSource = dto.PaymentSource,
            BankDepositReference = dto.BankDepositReference?.Trim(),
            PayrollFolio = dto.PayrollFolio?.Trim(),
            SettlementFolio = dto.SettlementFolio?.Trim(),
            BalanceAfterPayment = loan.OutstandingBalance,
            Status = "APLICADO",
            Notes = dto.Notes
        };

        _context.SavingsLoanPayments.Add(payment);
        await _context.SaveChangesAsync(cancellationToken);

        return MapToPaymentDto(payment);
    }

    private static SavingsLoanDto MapToLoanDto(SavingsLoan l) => new(
        l.Id,
        l.CompanyId,
        l.LoanFolio,
        l.SavingsAccountId,
        l.EmployeeId,
        l.EmployeeFullName,
        l.PrincipalAmount,
        l.InterestRatePercentage,
        l.TotalInterestAmount,
        l.TotalAmountPayable,
        l.TermInstallmentsCount,
        l.InstallmentAmount,
        l.DeductionPeriodicity,
        l.LoanType,
        l.LoanDateUtc,
        l.MaturityDateUtc,
        l.PresidentApprovalUserId,
        l.PresidentApprovalDateUtc,
        l.TreasurerApprovalUserId,
        l.TreasurerApprovalDateUtc,
        l.CommissionerApprovalUserId,
        l.CommissionerApprovalDateUtc,
        l.TotalAmountPaid,
        l.OutstandingBalance,
        l.Status,
        l.RejectionReason,
        l.Notes,
        l.CreatedAtUtc
    );

    private static SavingsLoanPaymentDto MapToPaymentDto(SavingsLoanPayment p) => new(
        p.Id,
        p.CompanyId,
        p.PaymentFolio,
        p.SavingsLoanId,
        p.PrincipalAmount,
        p.InterestAmount,
        p.TotalPaymentAmount,
        p.PaymentDateUtc,
        p.PaymentSource,
        p.BankDepositReference,
        p.PayrollFolio,
        p.SettlementFolio,
        p.BalanceAfterPayment,
        p.Status,
        p.Notes,
        p.CreatedAtUtc
    );
}
