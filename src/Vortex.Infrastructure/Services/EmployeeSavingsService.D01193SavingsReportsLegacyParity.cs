using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class EmployeeSavingsService
{
    public async Task<Result<SavingsContributionsReportResultLegacyDto>> QuerySavingsContributionsReportLegacyAsync(
        int companyId,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        int? contributionId = null,
        string? contributionFolio = null,
        string? employeeSearch = null,
        decimal? contributionAmount = null,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<SavingsContributionsReportResultLegacyDto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        // Legacy default window (brwReporteCajadeAhorroAportaciones.aspx.cs L26-27): Month-start .. Today
        var today = DateTime.UtcNow.Date;
        var start = DateTime.SpecifyKind((startDateUtc ?? new DateTime(today.Year, today.Month, 1)).Date, DateTimeKind.Utc);
        var rawEnd = endDateUtc ?? today;
        var end = DateTime.SpecifyKind(rawEnd.TimeOfDay == TimeSpan.Zero ? rawEnd.Date.AddDays(1).AddTicks(-1) : rawEnd, DateTimeKind.Utc);

        var accountsMap = await _context.EmployeeSavingsAccounts
            .AsNoTracking()
            .Where(a => a.CompanyId == companyId && !a.IsDeleted)
            .ToDictionaryAsync(a => a.Id, cancellationToken);

        var query = _context.SavingsContributions
            .AsNoTracking()
            .Where(c => c.CompanyId == companyId
                && !c.IsDeleted
                && c.ContributionDateUtc >= start
                && c.ContributionDateUtc <= end);

        if (contributionId is > 0)
            query = query.Where(c => c.Id == contributionId.Value);

        if (!string.IsNullOrWhiteSpace(contributionFolio))
        {
            var term = contributionFolio.Trim();
            query = query.Where(c => c.ContributionFolio.Contains(term));
        }

        if (contributionAmount is > 0m)
            query = query.Where(c => c.ContributionAmount == contributionAmount.Value);

        var rawList = await query
            .OrderByDescending(c => c.ContributionDateUtc)
            .ThenByDescending(c => c.Id)
            .ToListAsync(cancellationToken);

        var items = new List<SavingsContributionReportItemLegacyDto>(rawList.Count);
        foreach (var c in rawList)
        {
            accountsMap.TryGetValue(c.SavingsAccountId, out var acc);
            var fullName = acc?.EmployeeFullName ?? string.Empty;
            var accNum = acc?.AccountNumber ?? string.Empty;

            if (!string.IsNullOrWhiteSpace(employeeSearch))
            {
                var term = employeeSearch.Trim();
                if (!fullName.Contains(term, StringComparison.OrdinalIgnoreCase) &&
                    !accNum.Contains(term, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }
            }

            items.Add(new SavingsContributionReportItemLegacyDto(
                c.Id,
                c.ContributionFolio,
                c.SavingsAccountId,
                c.EmployeeId,
                fullName,
                accNum,
                c.ContributionType,
                c.ContributionAmount,
                c.ContributionDateUtc,
                c.PaymentModule,
                c.Status));
        }

        return Result<SavingsContributionsReportResultLegacyDto>.Success(
            new SavingsContributionsReportResultLegacyDto(
                companyId,
                start,
                end,
                items.Sum(i => i.ContributionAmount),
                items.Count,
                items));
    }

    public async Task<Result<SavingsLoansReportResultLegacyDto>> QuerySavingsLoansReportLegacyAsync(
        int companyId,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        int? loanId = null,
        string? loanFolio = null,
        string? employeeSearch = null,
        decimal? installmentAmount = null,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<SavingsLoansReportResultLegacyDto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        // Legacy default window (brwReporteCajadeAhorroPrestamos.aspx.cs L26-27): Month-start .. Today
        var today = DateTime.UtcNow.Date;
        var start = DateTime.SpecifyKind((startDateUtc ?? new DateTime(today.Year, today.Month, 1)).Date, DateTimeKind.Utc);
        var rawEnd = endDateUtc ?? today;
        var end = DateTime.SpecifyKind(rawEnd.TimeOfDay == TimeSpan.Zero ? rawEnd.Date.AddDays(1).AddTicks(-1) : rawEnd, DateTimeKind.Utc);

        var query = _context.SavingsLoans
            .AsNoTracking()
            .Where(l => l.CompanyId == companyId
                && !l.IsDeleted
                && l.LoanDateUtc >= start
                && l.LoanDateUtc <= end);

        if (loanId is > 0)
            query = query.Where(l => l.Id == loanId.Value);

        if (!string.IsNullOrWhiteSpace(loanFolio))
        {
            var term = loanFolio.Trim();
            query = query.Where(l => l.LoanFolio.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(employeeSearch))
        {
            var term = employeeSearch.Trim();
            query = query.Where(l => l.EmployeeFullName.Contains(term));
        }

        if (installmentAmount is > 0m)
            query = query.Where(l => l.InstallmentAmount == installmentAmount.Value);

        var items = await query
            .OrderByDescending(l => l.LoanDateUtc)
            .ThenByDescending(l => l.Id)
            .Select(l => new SavingsLoanReportItemLegacyDto(
                l.Id,
                l.LoanFolio,
                l.SavingsAccountId,
                l.EmployeeId,
                l.EmployeeFullName,
                l.LoanType,
                l.PrincipalAmount,
                l.TotalInterestAmount,
                l.TotalAmountPayable,
                l.InstallmentAmount,
                l.TotalAmountPaid,
                l.TotalAmountPayable - l.TotalAmountPaid,
                l.LoanDateUtc,
                l.DeductionPeriodicity,
                l.Status))
            .ToListAsync(cancellationToken);

        return Result<SavingsLoansReportResultLegacyDto>.Success(
            new SavingsLoansReportResultLegacyDto(
                companyId,
                start,
                end,
                items.Sum(i => i.PrincipalAmount),
                items.Sum(i => i.InstallmentAmount),
                items.Sum(i => i.OutstandingBalance),
                items.Count,
                items));
    }
}
