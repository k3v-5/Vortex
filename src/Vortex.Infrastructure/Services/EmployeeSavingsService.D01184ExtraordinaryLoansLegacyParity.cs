using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class EmployeeSavingsService
{
    public async Task<Result<List<ExtraordinarySavingsLoanBrowseItemLegacyDto>>> QueryExtraordinarySavingsLoansLegacyAsync(
        int companyId,
        int? loanId = null,
        string? employeeName = null,
        string? classification = null,
        string? status = null,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<List<ExtraordinarySavingsLoanBrowseItemLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _context.SavingsLoans.AsNoTracking().Where(l => l.CompanyId == companyId);
        if (loanId.HasValue && loanId.Value > 0)
            query = query.Where(l => l.Id == loanId.Value);
        if (!string.IsNullOrWhiteSpace(employeeName))
            query = query.Where(l => l.EmployeeFullName.ToUpper().Contains(employeeName.Trim().ToUpperInvariant()));
        if (!string.IsNullOrWhiteSpace(classification) && !string.Equals(classification.Trim(), "TODOS", StringComparison.OrdinalIgnoreCase))
            query = query.Where(l => l.LoanType.ToUpper() == classification.Trim().ToUpperInvariant());
        if (!string.IsNullOrWhiteSpace(status) && !string.Equals(status.Trim(), "TODOS", StringComparison.OrdinalIgnoreCase))
            query = query.Where(l => l.Status.ToUpper() == status.Trim().ToUpperInvariant());

        var rows = await query.OrderByDescending(l => l.LoanDateUtc).ThenByDescending(l => l.Id).ToListAsync(cancellationToken);
        return Result<List<ExtraordinarySavingsLoanBrowseItemLegacyDto>>.Success(rows.Select(MapExtraordinaryLoanDto).ToList());
    }

    public async Task<Result<ExtraordinarySavingsLoanBrowseItemLegacyDto>> DecideExtraordinarySavingsLoanLegacyAsync(
        ExtraordinarySavingsLoanDecisionLegacyRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.CompanyId <= 0 || request.LoanId <= 0)
            return Result<ExtraordinarySavingsLoanBrowseItemLegacyDto>.Failure("CompanyId y LoanId son obligatorios.", "VALIDATION_ERROR");

        var loan = await _context.SavingsLoans
            .FirstOrDefaultAsync(l => l.Id == request.LoanId && l.CompanyId == request.CompanyId, cancellationToken);
        if (loan is null)
            return Result<ExtraordinarySavingsLoanBrowseItemLegacyDto>.Failure($"Préstamo #{request.LoanId} no encontrado.", "NOT_FOUND");

        var role = request.CommitteeRole?.Trim().ToUpperInvariant() ?? string.Empty;
        if (role is not ("PRESIDENTE" or "TESORERO" or "COMISARIO"))
            return Result<ExtraordinarySavingsLoanBrowseItemLegacyDto>.Failure("Rol inválido. Use PRESIDENTE, TESORERO o COMISARIO.", "INVALID_COMMITTEE_ROLE");

        var actor = string.IsNullOrWhiteSpace(request.PerformedBy) ? "SYSTEM" : request.PerformedBy.Trim();
        var now = DateTime.UtcNow;

        if (request.Authorize)
        {
            if (role == "PRESIDENTE")
            {
                loan.PresidentApprovalUserId = actor;
                loan.PresidentApprovalDateUtc = now;
            }
            else if (role == "TESORERO")
            {
                loan.TreasurerApprovalUserId = actor;
                loan.TreasurerApprovalDateUtc = now;
            }
            else
            {
                loan.CommissionerApprovalUserId = actor;
                loan.CommissionerApprovalDateUtc = now;
            }

            var policy = _policyProvider.GetPolicy<IEmployeeSavingsPolicy>(request.CompanyId);
            bool requiresThree = policy.RequiresThreeCommitteeSignatures(loan.PrincipalAmount);
            bool hasThree = loan.PresidentApprovalDateUtc.HasValue && loan.TreasurerApprovalDateUtc.HasValue && loan.CommissionerApprovalDateUtc.HasValue;
            bool hasAny = loan.PresidentApprovalDateUtc.HasValue || loan.TreasurerApprovalDateUtc.HasValue || loan.CommissionerApprovalDateUtc.HasValue;

            if ((requiresThree && hasThree) || (!requiresThree && hasAny))
                loan.Status = "AUTORIZADO_COMITE";
        }
        else
        {
            if (role == "PRESIDENTE")
            {
                loan.PresidentApprovalUserId = null;
                loan.PresidentApprovalDateUtc = null;
            }
            else if (role == "TESORERO")
            {
                loan.TreasurerApprovalUserId = null;
                loan.TreasurerApprovalDateUtc = null;
            }
            else
            {
                loan.CommissionerApprovalUserId = null;
                loan.CommissionerApprovalDateUtc = null;
            }

            loan.Status = "CANCELADO_COMITE";
            loan.RejectionReason = string.IsNullOrWhiteSpace(request.Reason)
                ? $"Cancelación emitida por {role}"
                : request.Reason.Trim();
        }

        loan.UpdatedAtUtc = now;
        loan.UpdatedBy = actor;
        await _context.SaveChangesAsync(cancellationToken);
        return Result<ExtraordinarySavingsLoanBrowseItemLegacyDto>.Success(MapExtraordinaryLoanDto(loan));
    }

    private static ExtraordinarySavingsLoanBrowseItemLegacyDto MapExtraordinaryLoanDto(SavingsLoan l) => new(
        l.Id, l.CompanyId, l.LoanFolio, l.EmployeeId, l.EmployeeFullName, l.LoanType,
        l.PrincipalAmount, l.TotalAmountPayable, l.TermInstallmentsCount, l.Status,
        l.PresidentApprovalUserId, l.TreasurerApprovalUserId, l.CommissionerApprovalUserId);
}
