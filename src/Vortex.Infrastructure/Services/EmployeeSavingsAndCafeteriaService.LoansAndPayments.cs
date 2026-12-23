using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Dtos;
using Vortex.Application.Services;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class EmployeeSavingsAndCafeteriaService
{
    public async Task<IEnumerable<SavingsLoanApplicationDto>> GetLoansAsync(int? companyId = null, string? status = null, CancellationToken cancellationToken = default)
    {
        var targetCompanyId = ResolveCompanyId(companyId);
        var query = _context.SavingsLoans.AsNoTracking().Where(l => l.CompanyId == targetCompanyId);

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(l => l.Status == status);
        }

        var list = await query.OrderByDescending(l => l.LoanDateUtc).ToListAsync(cancellationToken);
        var policy = SavingsAndCafeteriaPolicyFactory.GetPolicy(targetCompanyId);

        return list.Select(l => new SavingsLoanApplicationDto(
            l.Id,
            l.CompanyId,
            l.LoanFolio,
            l.SavingsAccountId,
            l.EmployeeId,
            l.EmployeeFullName,
            "OPERADOR",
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
            l.TotalAmountPaid,
            l.OutstandingBalance,
            l.Status,
            policy.RequiresTripartiteApproval(l.PrincipalAmount),
            !string.IsNullOrEmpty(l.PresidentApprovalUserId),
            !string.IsNullOrEmpty(l.TreasurerApprovalUserId),
            !string.IsNullOrEmpty(l.CommissionerApprovalUserId),
            l.RejectionReason
        ));
    }

    public async Task<SavingsLoanApplicationDto?> GetLoanByIdAsync(int id, int? companyId = null, CancellationToken cancellationToken = default)
    {
        var targetCompanyId = ResolveCompanyId(companyId);
        var l = await _context.SavingsLoans.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == targetCompanyId, cancellationToken);
        if (l == null) return null;

        var policy = SavingsAndCafeteriaPolicyFactory.GetPolicy(targetCompanyId);

        return new SavingsLoanApplicationDto(
            l.Id,
            l.CompanyId,
            l.LoanFolio,
            l.SavingsAccountId,
            l.EmployeeId,
            l.EmployeeFullName,
            "OPERADOR",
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
            l.TotalAmountPaid,
            l.OutstandingBalance,
            l.Status,
            policy.RequiresTripartiteApproval(l.PrincipalAmount),
            !string.IsNullOrEmpty(l.PresidentApprovalUserId),
            !string.IsNullOrEmpty(l.TreasurerApprovalUserId),
            !string.IsNullOrEmpty(l.CommissionerApprovalUserId),
            l.RejectionReason
        );
    }

    public async Task<SavingsLoanApplicationDto> RequestLoanAsync(RequestSavingsLoanApplication request, int? companyId = null, CancellationToken cancellationToken = default)
    {
        var validation = await _requestLoanValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            throw new ValidationException(validation.Errors);

        var targetCompanyId = ResolveCompanyId(companyId);
        var policy = SavingsAndCafeteriaPolicyFactory.GetPolicy(targetCompanyId);

        var account = await _context.EmployeeSavingsAccounts
            .FirstOrDefaultAsync(a => a.Id == request.SavingsAccountId && a.CompanyId == targetCompanyId, cancellationToken);
        if (account == null)
            throw new KeyNotFoundException($"Cuenta de ahorro #{request.SavingsAccountId} no encontrada.");

        var maxLoanAllowed = account.TotalAccumulatedSavings * (policy.MaxLoanPercentageOfSavingsBalance / 100.0m);
        if (request.PrincipalAmount > maxLoanAllowed && maxLoanAllowed > 0)
        {
            throw new InvalidOperationException($"El monto solicitado (${request.PrincipalAmount:N2}) excede el límite permitido por política de empresa (${maxLoanAllowed:N2}, {policy.MaxLoanPercentageOfSavingsBalance}% del saldo acumulado).");
        }

        var schedule = policy.GenerateAmortizationSchedule(request.PrincipalAmount, request.TermInstallmentsCount, request.DeductionPeriodicity, DateTime.UtcNow);
        var totalInterest = schedule.Sum(s => s.InterestAmount);
        var totalPayable = request.PrincipalAmount + totalInterest;
        var installmentAmount = schedule.FirstOrDefault()?.TotalInstallmentAmount ?? (totalPayable / request.TermInstallmentsCount);
        var maturityDate = schedule.LastOrDefault()?.DueDateUtc ?? DateTime.UtcNow.AddMonths(request.TermInstallmentsCount);

        var count = await _context.SavingsLoans.CountAsync(l => l.CompanyId == targetCompanyId, cancellationToken);
        var folio = $"PREST-{DateTime.UtcNow.Year}-{count + 1:D5}";

        var loan = new SavingsLoan
        {
            CompanyId = targetCompanyId,
            LoanFolio = folio,
            SavingsAccountId = account.Id,
            EmployeeId = account.EmployeeId,
            EmployeeFullName = account.EmployeeFullName,
            PrincipalAmount = request.PrincipalAmount,
            InterestRatePercentage = policy.AnnualLoanInterestRate,
            TotalInterestAmount = totalInterest,
            TotalAmountPayable = totalPayable,
            TermInstallmentsCount = request.TermInstallmentsCount,
            InstallmentAmount = installmentAmount,
            DeductionPeriodicity = request.DeductionPeriodicity.ToUpperInvariant(),
            LoanType = request.LoanType.ToUpperInvariant(),
            LoanDateUtc = DateTime.UtcNow,
            MaturityDateUtc = maturityDate,
            TotalAmountPaid = 0m,
            Status = "SOLICITADO",
            Notes = request.Notes
        };

        _context.SavingsLoans.Add(loan);

        account.TotalLoansBorrowed += request.PrincipalAmount;
        account.CurrentOutstandingLoanBalance += totalPayable;
        account.UpdatedAtUtc = DateTime.UtcNow;

        await LogAuditAsync(targetCompanyId, "SavingsLoan", loan.Id, "REQUEST_LOAN", null, loan, policy, cancellationToken);

        await _context.SaveChangesAsync(cancellationToken);

        return new SavingsLoanApplicationDto(
            loan.Id,
            loan.CompanyId,
            loan.LoanFolio,
            loan.SavingsAccountId,
            loan.EmployeeId,
            loan.EmployeeFullName,
            account.EmployeePosition,
            loan.PrincipalAmount,
            loan.InterestRatePercentage,
            loan.TotalInterestAmount,
            loan.TotalAmountPayable,
            loan.TermInstallmentsCount,
            loan.InstallmentAmount,
            loan.DeductionPeriodicity,
            loan.LoanType,
            loan.LoanDateUtc,
            loan.MaturityDateUtc,
            0m,
            loan.TotalAmountPayable,
            loan.Status,
            policy.RequiresTripartiteApproval(loan.PrincipalAmount),
            false,
            false,
            false,
            null
        );
    }

    public async Task<SavingsLoanApplicationDto> TripartiteApproveLoanAsync(TripartiteApproveLoanRequest request, int? companyId = null, CancellationToken cancellationToken = default)
    {
        var validation = await _tripartiteApproveLoanValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            throw new ValidationException(validation.Errors);

        var targetCompanyId = ResolveCompanyId(companyId);
        var loan = await _context.SavingsLoans
            .FirstOrDefaultAsync(l => l.Id == request.LoanId && l.CompanyId == targetCompanyId, cancellationToken);
        if (loan == null)
            throw new KeyNotFoundException($"Préstamo #{request.LoanId} no encontrado.");

        var policy = SavingsAndCafeteriaPolicyFactory.GetPolicy(targetCompanyId);
        var role = request.ApproverRole.ToUpperInvariant();

        switch (role)
        {
            case "PRESIDENTE":
                loan.PresidentApprovalUserId = request.ApproverUserId;
                loan.PresidentApprovalDateUtc = DateTime.UtcNow;
                break;
            case "TESORERO":
                loan.TreasurerApprovalUserId = request.ApproverUserId;
                loan.TreasurerApprovalDateUtc = DateTime.UtcNow;
                break;
            case "COMISARIO":
                loan.CommissionerApprovalUserId = request.ApproverUserId;
                loan.CommissionerApprovalDateUtc = DateTime.UtcNow;
                break;
        }

        bool requiresTripartite = policy.RequiresTripartiteApproval(loan.PrincipalAmount);
        bool allApproved = false;

        if (requiresTripartite)
        {
            allApproved = !string.IsNullOrEmpty(loan.PresidentApprovalUserId) &&
                          !string.IsNullOrEmpty(loan.TreasurerApprovalUserId) &&
                          !string.IsNullOrEmpty(loan.CommissionerApprovalUserId);
        }
        else
        {
            allApproved = !string.IsNullOrEmpty(loan.TreasurerApprovalUserId) || !string.IsNullOrEmpty(loan.PresidentApprovalUserId);
        }

        if (allApproved)
        {
            loan.Status = "AUTORIZADO_COMITE";
        }

        loan.UpdatedAtUtc = DateTime.UtcNow;
        loan.UpdatedBy = request.ApproverUserId;

        var signaturePayload = $"{loan.LoanFolio}|{role}|{request.ApproverUserId}|{loan.PrincipalAmount}|{DateTime.UtcNow:O}";
        var hmac = policy.SignTransaction(signaturePayload, request.SecretKey);

        await LogAuditAsync(targetCompanyId, "SavingsLoan", loan.Id, $"APPROVE_LOAN_{role}", null, new { loan.LoanFolio, Approver = request.ApproverUserId, Hmac = hmac }, policy, cancellationToken);

        await _context.SaveChangesAsync(cancellationToken);

        return new SavingsLoanApplicationDto(
            loan.Id,
            loan.CompanyId,
            loan.LoanFolio,
            loan.SavingsAccountId,
            loan.EmployeeId,
            loan.EmployeeFullName,
            "OPERADOR",
            loan.PrincipalAmount,
            loan.InterestRatePercentage,
            loan.TotalInterestAmount,
            loan.TotalAmountPayable,
            loan.TermInstallmentsCount,
            loan.InstallmentAmount,
            loan.DeductionPeriodicity,
            loan.LoanType,
            loan.LoanDateUtc,
            loan.MaturityDateUtc,
            loan.TotalAmountPaid,
            loan.OutstandingBalance,
            loan.Status,
            requiresTripartite,
            !string.IsNullOrEmpty(loan.PresidentApprovalUserId),
            !string.IsNullOrEmpty(loan.TreasurerApprovalUserId),
            !string.IsNullOrEmpty(loan.CommissionerApprovalUserId),
            loan.RejectionReason
        );
    }

    public async Task<SavingsLoanApplicationDto> RecordLoanPaymentAsync(RecordLoanPaymentRequest request, int? companyId = null, CancellationToken cancellationToken = default)
    {
        var targetCompanyId = ResolveCompanyId(companyId);
        var loan = await _context.SavingsLoans
            .FirstOrDefaultAsync(l => l.Id == request.LoanId && l.CompanyId == targetCompanyId, cancellationToken);
        if (loan == null)
            throw new KeyNotFoundException($"Préstamo #{request.LoanId} no encontrado.");

        if (request.PaymentAmount <= 0)
            throw new InvalidOperationException("El monto del abono debe ser mayor a cero.");

        var count = await _context.SavingsLoanPayments.CountAsync(p => p.CompanyId == targetCompanyId, cancellationToken);
        var paymentFolio = $"ABON-{DateTime.UtcNow.Year}-{count + 1:D5}";

        var interestPortion = Math.Min(request.PaymentAmount * 0.15m, loan.TotalInterestAmount);
        var principalPortion = request.PaymentAmount - interestPortion;

        loan.TotalAmountPaid += request.PaymentAmount;
        if (loan.TotalAmountPaid >= loan.TotalAmountPayable)
        {
            loan.Status = "LIQUIDADO";
        }
        else
        {
            loan.Status = "EN_AMORTIZACION";
        }

        var payment = new SavingsLoanPayment
        {
            CompanyId = targetCompanyId,
            PaymentFolio = paymentFolio,
            SavingsLoanId = loan.Id,
            PrincipalAmount = principalPortion,
            InterestAmount = interestPortion,
            TotalPaymentAmount = request.PaymentAmount,
            PaymentDateUtc = DateTime.UtcNow,
            PaymentSource = request.PaymentSource,
            BankDepositReference = request.BankDepositReference,
            BalanceAfterPayment = Math.Max(0m, loan.TotalAmountPayable - loan.TotalAmountPaid),
            Status = "APLICADO",
            Notes = request.Notes
        };

        _context.SavingsLoanPayments.Add(payment);

        var account = await _context.EmployeeSavingsAccounts.FirstOrDefaultAsync(a => a.Id == loan.SavingsAccountId, cancellationToken);
        if (account != null)
        {
            account.CurrentOutstandingLoanBalance = Math.Max(0m, account.CurrentOutstandingLoanBalance - request.PaymentAmount);
            account.UpdatedAtUtc = DateTime.UtcNow;
        }

        var policy = SavingsAndCafeteriaPolicyFactory.GetPolicy(targetCompanyId);
        await LogAuditAsync(targetCompanyId, "SavingsLoanPayment", payment.Id, "RECORD_PAYMENT", null, payment, policy, cancellationToken);

        await _context.SaveChangesAsync(cancellationToken);

        return new SavingsLoanApplicationDto(
            loan.Id,
            loan.CompanyId,
            loan.LoanFolio,
            loan.SavingsAccountId,
            loan.EmployeeId,
            loan.EmployeeFullName,
            "OPERADOR",
            loan.PrincipalAmount,
            loan.InterestRatePercentage,
            loan.TotalInterestAmount,
            loan.TotalAmountPayable,
            loan.TermInstallmentsCount,
            loan.InstallmentAmount,
            loan.DeductionPeriodicity,
            loan.LoanType,
            loan.LoanDateUtc,
            loan.MaturityDateUtc,
            loan.TotalAmountPaid,
            loan.OutstandingBalance,
            loan.Status,
            policy.RequiresTripartiteApproval(loan.PrincipalAmount),
            !string.IsNullOrEmpty(loan.PresidentApprovalUserId),
            !string.IsNullOrEmpty(loan.TreasurerApprovalUserId),
            !string.IsNullOrEmpty(loan.CommissionerApprovalUserId),
            loan.RejectionReason
        );
    }

}
