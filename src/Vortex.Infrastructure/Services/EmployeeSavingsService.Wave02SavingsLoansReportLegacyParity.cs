using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class EmployeeSavingsService
{
    public async Task<Result<SavingsFundLoansFilterReportWave02Dto>> QuerySavingsFundLoansByFilterWave02Async(
        int companyId,
        string? filter = null,
        string? status = null,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<SavingsFundLoansFilterReportWave02Dto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var query = _context.SavingsLoans
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(l => !l.IsDeleted && l.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(status))
        {
            var st = status.Trim().ToUpperInvariant();
            query = query.Where(l => l.Status.ToUpper() == st);
        }

        var rows = await query
            .OrderByDescending(l => l.LoanDateUtc)
            .ThenByDescending(l => l.Id)
            .ToListAsync(cancellationToken);

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var term = filter.Trim();
            rows = rows.Where(l =>
                l.LoanFolio.Contains(term, StringComparison.OrdinalIgnoreCase)
                || l.EmployeeFullName.Contains(term, StringComparison.OrdinalIgnoreCase)
                || l.LoanType.Contains(term, StringComparison.OrdinalIgnoreCase)
                || l.DeductionPeriodicity.Contains(term, StringComparison.OrdinalIgnoreCase)
                || l.Status.Contains(term, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        var items = rows.Select(l => new SavingsFundLoanFilterItemWave02Dto(
            l.Id,
            l.LoanFolio,
            l.SavingsAccountId,
            l.EmployeeId,
            l.EmployeeFullName,
            l.LoanType,
            l.DeductionPeriodicity,
            l.PrincipalAmount,
            l.TotalAmountPayable,
            l.TotalAmountPaid,
            l.TotalAmountPayable - l.TotalAmountPaid,
            l.InstallmentAmount,
            l.TermInstallmentsCount,
            l.LoanDateUtc,
            l.MaturityDateUtc,
            l.Status)).ToList();

        return Result<SavingsFundLoansFilterReportWave02Dto>.Success(
            new SavingsFundLoansFilterReportWave02Dto(
                companyId,
                items.Count,
                items.Sum(i => i.PrincipalAmount),
                items.Sum(i => i.TotalAmountPayable),
                items.Sum(i => i.RemainingBalance),
                items));
    }
}
