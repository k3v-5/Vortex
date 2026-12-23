using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.SavingsAndLoans.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class SavingsAndLoansService
{
    #region Pagos de Préstamo

    public async Task<Result<List<SavingsLoanPaymentDto>>> GetLoanPaymentsAsync(
        int companyId,
        int loanId,
        CancellationToken ct = default)
    {
        try
        {
            var payments = await _dbContext.SavingsLoanPayments
                .AsNoTracking()
                .Where(p => p.CompanyId == companyId && p.SavingsLoanId == loanId && !p.IsDeleted)
                .OrderByDescending(p => p.PaymentDateUtc)
                .Select(p => new SavingsLoanPaymentDto(
                    p.Id,
                    p.CompanyId,
                    p.SavingsLoanId,
                    0,
                    p.PaymentDateUtc,
                    p.PrincipalAmount,
                    p.InterestAmount,
                    p.TotalPaymentAmount,
                    p.PaymentSource,
                    p.PayrollFolio,
                    p.Status,
                    p.Notes))
                .ToListAsync(ct);

            return Result<List<SavingsLoanPaymentDto>>.Success(payments);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar pagos del préstamo {LoanId} para empresa {CompanyId}", loanId, companyId);
            return Result<List<SavingsLoanPaymentDto>>.Failure($"Error al consultar amortizaciones: {ex.Message}");
        }
    }

    public async Task<Result<SavingsLoanPaymentDto>> CreateLoanPaymentAsync(
        RegisterLoanPaymentRequest request,
        int companyId,
        string user,
        CancellationToken ct = default)
    {
        try
        {
            var loan = await _dbContext.SavingsLoans
                .FirstOrDefaultAsync(l => l.Id == request.LoanId && l.CompanyId == companyId && !l.IsDeleted, ct);

            if (loan == null)
                return Result<SavingsLoanPaymentDto>.Failure("El préstamo no existe.");

            if (loan.Status != "ACTIVO")
                return Result<SavingsLoanPaymentDto>.Failure($"No se pueden aplicar abonos a un préstamo en estatus '{loan.Status}'.");

            decimal interestRatio = loan.TotalAmountPayable > 0 ? loan.TotalInterestAmount / loan.TotalAmountPayable : 0m;
            decimal interestPaid = Math.Round(request.AmountPaid * interestRatio, 2);
            decimal principalPaid = request.AmountPaid - interestPaid;

            string folio = $"ABON-{DateTime.UtcNow:yyyyMM}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";

            var payment = new SavingsLoanPayment
            {
                CompanyId = companyId,
                PaymentFolio = folio,
                SavingsLoanId = request.LoanId,
                PrincipalAmount = principalPaid,
                InterestAmount = interestPaid,
                TotalPaymentAmount = request.AmountPaid,
                PaymentDateUtc = DateTime.UtcNow,
                PaymentSource = request.PaymentMethod.Trim().ToUpperInvariant(),
                PayrollFolio = request.PayrollPeriodCode?.Trim(),
                Status = "APLICADO",
                Notes = request.Notes?.Trim(),
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = user
            };

            _dbContext.SavingsLoanPayments.Add(payment);

            loan.TotalAmountPaid += request.AmountPaid;

            if (loan.TotalAmountPaid >= loan.TotalAmountPayable)
            {
                loan.Status = "LIQUIDADO";
            }

            loan.UpdatedAtUtc = DateTime.UtcNow;
            loan.UpdatedBy = user;

            await _dbContext.SaveChangesAsync(ct);

            var dto = new SavingsLoanPaymentDto(
                payment.Id,
                payment.CompanyId,
                payment.SavingsLoanId,
                request.WorkerId,
                payment.PaymentDateUtc,
                payment.PrincipalAmount,
                payment.InterestAmount,
                payment.TotalPaymentAmount,
                payment.PaymentSource,
                payment.PayrollFolio,
                payment.Status,
                payment.Notes);

            return Result<SavingsLoanPaymentDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar amortización de préstamo en empresa {CompanyId}", companyId);
            return Result<SavingsLoanPaymentDto>.Failure($"Error al registrar amortización: {ex.Message}");
        }
    }

    #endregion

    #region Apoyos Económicos y Sindicales

    public async Task<Result<List<OperatorEconomicSupportDto>>> GetEconomicSupportsAsync(
        int companyId,
        string? supportType = null,
        CancellationToken ct = default)
    {
        try
        {
            var query = _dbContext.OperatorEconomicSupports
                .AsNoTracking()
                .Where(s => s.CompanyId == companyId && !s.IsDeleted);

            if (!string.IsNullOrWhiteSpace(supportType) && supportType != "ALL")
                query = query.Where(s => s.SupportType == supportType.Trim().ToUpperInvariant());

            var list = await query
                .OrderByDescending(s => s.ApprovalDate)
                .Select(s => new OperatorEconomicSupportDto(
                    s.Id,
                    s.CompanyId,
                    s.SupportCode,
                    s.WorkerId,
                    s.WorkerFullName,
                    s.SupportType,
                    s.TotalAmountApproved,
                    s.MonthlyRecoveryAmount,
                    s.RecoveredAmount,
                    s.BalanceDue,
                    s.IsNonRefundable,
                    s.ApprovalDate,
                    s.ApprovedBy,
                    s.Status,
                    s.Justification))
                .ToListAsync(ct);

            return Result<List<OperatorEconomicSupportDto>>.Success(list);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar apoyos económicos para empresa {CompanyId}", companyId);
            return Result<List<OperatorEconomicSupportDto>>.Failure($"Error al consultar apoyos económicos: {ex.Message}");
        }
    }

    public async Task<Result<OperatorEconomicSupportDto>> CreateEconomicSupportAsync(
        CreateEconomicSupportRequest request,
        int companyId,
        string user,
        CancellationToken ct = default)
    {
        try
        {
            var policy = _policyProvider.GetPolicy<ISavingsAndLoansPolicy>(companyId);
            if (!policy.ValidateEconomicSupport(request.SupportType, request.TotalAmountApproved, request.IsNonRefundable, out var policyError))
            {
                return Result<OperatorEconomicSupportDto>.Failure(policyError);
            }

            decimal balanceDue = request.IsNonRefundable ? 0m : request.TotalAmountApproved;

            var entity = new OperatorEconomicSupport
            {
                CompanyId = companyId,
                SupportCode = request.SupportCode.Trim().ToUpperInvariant(),
                WorkerId = request.WorkerId,
                WorkerFullName = request.WorkerFullName.Trim(),
                SupportType = request.SupportType.Trim().ToUpperInvariant(),
                TotalAmountApproved = request.TotalAmountApproved,
                MonthlyRecoveryAmount = request.IsNonRefundable ? 0m : request.MonthlyRecoveryAmount,
                RecoveredAmount = 0m,
                BalanceDue = balanceDue,
                IsNonRefundable = request.IsNonRefundable,
                ApprovalDate = DateTime.UtcNow,
                ApprovedBy = string.IsNullOrWhiteSpace(request.ApprovedBy) ? user : request.ApprovedBy.Trim(),
                Status = "ACTIVO",
                Justification = request.Justification?.Trim(),
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = user
            };

            _dbContext.OperatorEconomicSupports.Add(entity);
            await _dbContext.SaveChangesAsync(ct);

            var dto = new OperatorEconomicSupportDto(
                entity.Id,
                entity.CompanyId,
                entity.SupportCode,
                entity.WorkerId,
                entity.WorkerFullName,
                entity.SupportType,
                entity.TotalAmountApproved,
                entity.MonthlyRecoveryAmount,
                entity.RecoveredAmount,
                entity.BalanceDue,
                entity.IsNonRefundable,
                entity.ApprovalDate,
                entity.ApprovedBy,
                entity.Status,
                entity.Justification);

            return Result<OperatorEconomicSupportDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar apoyo económico en empresa {CompanyId}", companyId);
            return Result<OperatorEconomicSupportDto>.Failure($"Error al registrar apoyo económico: {ex.Message}");
        }
    }

    #endregion
}
