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
    #region Aportaciones

    public async Task<Result<List<SavingsContributionDto>>> GetContributionsAsync(
        int companyId,
        int? accountId = null,
        CancellationToken ct = default)
    {
        try
        {
            var query = _dbContext.SavingsContributions
                .AsNoTracking()
                .Where(c => c.CompanyId == companyId && !c.IsDeleted);

            if (accountId.HasValue && accountId.Value > 0)
                query = query.Where(c => c.SavingsAccountId == accountId.Value);

            var list = await query
                .OrderByDescending(c => c.ContributionDateUtc)
                .Select(c => new SavingsContributionDto(
                    c.Id,
                    c.CompanyId,
                    c.SavingsAccountId,
                    c.EmployeeId,
                    c.ContributionType,
                    c.ContributionAmount,
                    c.ContributionDateUtc,
                    c.PayrollReceiptFolio,
                    c.Status,
                    c.Notes))
                .ToListAsync(ct);

            return Result<List<SavingsContributionDto>>.Success(list);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar aportaciones de caja de ahorro en empresa {CompanyId}", companyId);
            return Result<List<SavingsContributionDto>>.Failure($"Error al consultar aportaciones: {ex.Message}");
        }
    }

    public async Task<Result<SavingsContributionDto>> CreateContributionAsync(
        RegisterSavingsContributionRequest request,
        int companyId,
        string user,
        CancellationToken ct = default)
    {
        try
        {
            var account = await _dbContext.EmployeeSavingsAccounts
                .FirstOrDefaultAsync(a => a.Id == request.AccountId && a.CompanyId == companyId && !a.IsDeleted, ct);

            if (account == null)
                return Result<SavingsContributionDto>.Failure("La cuenta de ahorro del colaborador no existe.");

            string folio = $"APOR-{DateTime.UtcNow:yyyyMM}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";

            var entity = new SavingsContribution
            {
                CompanyId = companyId,
                ContributionFolio = folio,
                SavingsAccountId = request.AccountId,
                EmployeeId = request.WorkerId,
                ContributionType = request.ContributionType.Trim().ToUpperInvariant(),
                ContributionAmount = request.Amount,
                ContributionDateUtc = request.ContributionDate == default ? DateTime.UtcNow : request.ContributionDate,
                PayrollReceiptFolio = request.PayrollPeriodCode?.Trim(),
                PaymentModule = "NOMINA",
                Status = "APLICADA",
                Notes = request.Notes?.Trim(),
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = user
            };

            _dbContext.SavingsContributions.Add(entity);

            account.TotalAccumulatedSavings += request.Amount;
            account.UpdatedAtUtc = DateTime.UtcNow;
            account.UpdatedBy = user;

            await _dbContext.SaveChangesAsync(ct);

            var dto = new SavingsContributionDto(
                entity.Id,
                entity.CompanyId,
                entity.SavingsAccountId,
                entity.EmployeeId,
                entity.ContributionType,
                entity.ContributionAmount,
                entity.ContributionDateUtc,
                entity.PayrollReceiptFolio,
                entity.Status,
                entity.Notes);

            return Result<SavingsContributionDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar aportación a caja de ahorro en empresa {CompanyId}", companyId);
            return Result<SavingsContributionDto>.Failure($"Error al registrar aportación: {ex.Message}");
        }
    }

    public async Task<Result<bool>> DeleteContributionAsync(
        int contributionId,
        int companyId,
        string user,
        CancellationToken ct = default)
    {
        try
        {
            var entity = await _dbContext.SavingsContributions
                .FirstOrDefaultAsync(c => c.Id == contributionId && c.CompanyId == companyId && !c.IsDeleted, ct);

            if (entity == null)
            {
                return Result<bool>.Failure($"Aportación a caja de ahorro {contributionId} no encontrada.");
            }

            entity.IsDeleted = true;
            entity.DeletedAtUtc = DateTime.UtcNow;
            entity.DeletedBy = user;
            entity.Status = "CANCELADA";
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = user;

            var account = await _dbContext.EmployeeSavingsAccounts
                .FirstOrDefaultAsync(a => a.Id == entity.SavingsAccountId && a.CompanyId == companyId && !a.IsDeleted, ct);

            if (account != null)
            {
                account.TotalAccumulatedSavings = Math.Max(0m, account.TotalAccumulatedSavings - entity.ContributionAmount);
                account.UpdatedAtUtc = DateTime.UtcNow;
                account.UpdatedBy = user;
            }

            await _dbContext.SaveChangesAsync(ct);
            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al eliminar aportación {Id} en empresa {CompanyId}", contributionId, companyId);
            return Result<bool>.Failure($"Error al eliminar aportación: {ex.Message}");
        }
    }

    #endregion

    #region Préstamos de Caja de Ahorro

    public async Task<Result<List<SavingsLoanDto>>> GetLoansAsync(
        int companyId,
        string? status = null,
        CancellationToken ct = default)
    {
        try
        {
            var query = _dbContext.SavingsLoans
                .AsNoTracking()
                .Where(l => l.CompanyId == companyId && !l.IsDeleted);

            if (!string.IsNullOrWhiteSpace(status) && status != "ALL")
                query = query.Where(l => l.Status == status.Trim().ToUpperInvariant());

            var loans = await query
                .OrderByDescending(l => l.LoanDateUtc)
                .Select(l => new SavingsLoanDto(
                    l.Id,
                    l.CompanyId,
                    l.SavingsAccountId,
                    l.EmployeeId,
                    l.EmployeeFullName,
                    0,
                    l.LoanFolio,
                    l.PrincipalAmount,
                    l.InterestRatePercentage,
                    l.TotalInterestAmount,
                    l.TotalAmountPayable,
                    l.InstallmentAmount,
                    l.TermInstallmentsCount,
                    Math.Max(0, l.TermInstallmentsCount - (int)(l.InstallmentAmount > 0 ? l.TotalAmountPaid / l.InstallmentAmount : 0)),
                    l.TotalAmountPayable - l.TotalAmountPaid,
                    l.LoanDateUtc,
                    l.PresidentApprovalDateUtc,
                    l.PresidentApprovalUserId,
                    l.LoanType,
                    l.Status,
                    l.Notes))
                .ToListAsync(ct);

            return Result<List<SavingsLoanDto>>.Success(loans);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar préstamos de caja de ahorro para empresa {CompanyId}", companyId);
            return Result<List<SavingsLoanDto>>.Failure($"Error al consultar préstamos: {ex.Message}");
        }
    }

    public async Task<Result<SavingsLoanDto>> ApplyForLoanAsync(
        ApplySavingsLoanRequest request,
        int companyId,
        string user,
        CancellationToken ct = default)
    {
        try
        {
            var account = await _dbContext.EmployeeSavingsAccounts
                .FirstOrDefaultAsync(a => a.Id == request.AccountId && a.CompanyId == companyId && !a.IsDeleted, ct);

            if (account == null)
                return Result<SavingsLoanDto>.Failure("La cuenta de ahorro del trabajador no existe.");

            var policy = _policyProvider.GetPolicy<ISavingsAndLoansPolicy>(companyId);
            if (!policy.ValidateLoanApplication(request.PrincipalAmount, account.TotalAccumulatedSavings, request.NumberOfInstallments, out var interestRate, out var policyError))
            {
                return Result<SavingsLoanDto>.Failure(policyError);
            }

            decimal interestPerInstallment = (interestRate / 100m) / 24.0m;
            decimal totalInterest = Math.Round(request.PrincipalAmount * interestPerInstallment * request.NumberOfInstallments, 2);
            decimal totalAmountToPay = request.PrincipalAmount + totalInterest;
            decimal biweeklyDeduction = Math.Round(totalAmountToPay / request.NumberOfInstallments, 2);

            string folio = $"PREST-{DateTime.UtcNow:yyyyMM}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";

            var loan = new SavingsLoan
            {
                CompanyId = companyId,
                SavingsAccountId = request.AccountId,
                EmployeeId = request.WorkerId,
                EmployeeFullName = request.WorkerFullName.Trim(),
                LoanFolio = folio,
                PrincipalAmount = request.PrincipalAmount,
                InterestRatePercentage = interestRate,
                TotalInterestAmount = totalInterest,
                TotalAmountPayable = totalAmountToPay,
                InstallmentAmount = biweeklyDeduction,
                TermInstallmentsCount = request.NumberOfInstallments,
                TotalAmountPaid = 0m,
                LoanDateUtc = DateTime.UtcNow,
                LoanType = string.IsNullOrWhiteSpace(request.LoanType) ? "ORDINARIO" : request.LoanType.Trim().ToUpperInvariant(),
                Status = "SOLICITADO",
                Notes = request.Notes?.Trim(),
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = user
            };

            _dbContext.SavingsLoans.Add(loan);
            await _dbContext.SaveChangesAsync(ct);

            var dto = new SavingsLoanDto(
                loan.Id,
                loan.CompanyId,
                loan.SavingsAccountId,
                loan.EmployeeId,
                loan.EmployeeFullName,
                account.SavingsCycleId,
                loan.LoanFolio,
                loan.PrincipalAmount,
                loan.InterestRatePercentage,
                loan.TotalInterestAmount,
                loan.TotalAmountPayable,
                loan.InstallmentAmount,
                loan.TermInstallmentsCount,
                loan.TermInstallmentsCount,
                loan.TotalAmountPayable,
                loan.LoanDateUtc,
                loan.PresidentApprovalDateUtc,
                loan.PresidentApprovalUserId,
                loan.LoanType,
                loan.Status,
                loan.Notes);

            return Result<SavingsLoanDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al solicitar préstamo de caja de ahorro en empresa {CompanyId}", companyId);
            return Result<SavingsLoanDto>.Failure($"Error al solicitar préstamo: {ex.Message}");
        }
    }

    public async Task<Result<SavingsLoanDto>> AuthorizeLoanAsync(
        AuthorizeSavingsLoanRequest request,
        int companyId,
        string user,
        CancellationToken ct = default)
    {
        try
        {
            var loan = await _dbContext.SavingsLoans
                .FirstOrDefaultAsync(l => l.Id == request.LoanId && l.CompanyId == companyId && !l.IsDeleted, ct);

            if (loan == null)
                return Result<SavingsLoanDto>.Failure("El préstamo no existe o fue eliminado.");

            if (loan.Status != "SOLICITADO")
                return Result<SavingsLoanDto>.Failure($"El préstamo ya se encuentra en estatus '{loan.Status}' y no puede ser dictaminado nuevamente.");

            if (request.Approve)
            {
                loan.Status = "ACTIVO";
                loan.PresidentApprovalDateUtc = DateTime.UtcNow;
                loan.PresidentApprovalUserId = string.IsNullOrWhiteSpace(request.AuthorizedBy) ? user : request.AuthorizedBy.Trim();
            }
            else
            {
                loan.Status = "RECHAZADO";
                loan.PresidentApprovalDateUtc = DateTime.UtcNow;
                loan.PresidentApprovalUserId = string.IsNullOrWhiteSpace(request.AuthorizedBy) ? user : request.AuthorizedBy.Trim();
                loan.RejectionReason = request.Notes;
            }

            loan.UpdatedAtUtc = DateTime.UtcNow;
            loan.UpdatedBy = user;

            await _dbContext.SaveChangesAsync(ct);

            var dto = new SavingsLoanDto(
                loan.Id,
                loan.CompanyId,
                loan.SavingsAccountId,
                loan.EmployeeId,
                loan.EmployeeFullName,
                0,
                loan.LoanFolio,
                loan.PrincipalAmount,
                loan.InterestRatePercentage,
                loan.TotalInterestAmount,
                loan.TotalAmountPayable,
                loan.InstallmentAmount,
                loan.TermInstallmentsCount,
                loan.TermInstallmentsCount,
                loan.TotalAmountPayable - loan.TotalAmountPaid,
                loan.LoanDateUtc,
                loan.PresidentApprovalDateUtc,
                loan.PresidentApprovalUserId,
                loan.LoanType,
                loan.Status,
                loan.Notes);

            return Result<SavingsLoanDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al autorizar préstamo de caja de ahorro en empresa {CompanyId}", companyId);
            return Result<SavingsLoanDto>.Failure($"Error al dictaminar préstamo: {ex.Message}");
        }
    }

    #endregion
}
