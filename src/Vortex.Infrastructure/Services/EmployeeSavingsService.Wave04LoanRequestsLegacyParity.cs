using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class EmployeeSavingsService
{
    public async Task<Result<SavingsLoanRequestsBrowserWave04ResponseDto>> GetSavingsLoanRequestsBrowserWave04Async(
        int companyId, int? employeeId = null, string? status = null, CancellationToken cancellationToken = default)
    {
        var query = _context.SavingsLoans.AsNoTracking()
            .Where(l => l.CompanyId == companyId && !l.IsDeleted);

        if (employeeId.HasValue)
            query = query.Where(l => l.EmployeeId == employeeId.Value);
        if (!string.IsNullOrWhiteSpace(status))
        {
            var st = status.Trim().ToUpperInvariant();
            query = query.Where(l => l.Status.ToUpper() == st);
        }

        var rows = await query.OrderByDescending(l => l.Id).Take(300)
            .Select(l => new SavingsLoanRequestRowWave04Dto(
                l.Id, l.LoanFolio, l.SavingsAccountId, l.EmployeeId, l.EmployeeFullName,
                l.PrincipalAmount, l.InterestRatePercentage, l.TotalInterestAmount,
                l.TotalAmountPayable, l.TermInstallmentsCount, l.InstallmentAmount,
                l.DeductionPeriodicity, l.LoanType, l.LoanDateUtc, l.Status))
            .ToListAsync(cancellationToken);

        return Result<SavingsLoanRequestsBrowserWave04ResponseDto>.Success(
            new SavingsLoanRequestsBrowserWave04ResponseDto(rows.Count, rows.Sum(r => r.PrincipalAmount), rows));
    }

    public async Task<Result<SavingsLoanRequestRowWave04Dto>> CreateSavingsLoanRequestWave04Async(
        int companyId, CreateSavingsLoanRequestWave04Request request, string user = "system", CancellationToken cancellationToken = default)
    {
        var account = await _context.EmployeeSavingsAccounts.AsNoTracking()
            .FirstOrDefaultAsync(a => a.CompanyId == companyId && a.EmployeeId == request.EmployeeId && !a.IsDeleted, cancellationToken);
        if (account is null)
            return Result<SavingsLoanRequestRowWave04Dto>.Failure("Trabajador sin cuenta de caja de ahorro activa.");

        var totalInterest = Math.Round(request.PrincipalAmount * request.InterestRatePercentage / 100m, 2);
        var totalPayable = request.PrincipalAmount + totalInterest;
        var installment = Math.Round(totalPayable / Math.Max(1, request.TermInstallmentsCount), 2);
        var now = DateTime.UtcNow;

        var loan = new SavingsLoan
        {
            CompanyId = companyId,
            LoanFolio = $"PREST-{now:yyyyMMddHHmmssfff}",
            SavingsAccountId = account.Id,
            EmployeeId = account.EmployeeId,
            EmployeeFullName = account.EmployeeFullName,
            PrincipalAmount = request.PrincipalAmount,
            InterestRatePercentage = request.InterestRatePercentage,
            TotalInterestAmount = totalInterest,
            TotalAmountPayable = totalPayable,
            TermInstallmentsCount = request.TermInstallmentsCount,
            InstallmentAmount = installment,
            DeductionPeriodicity = string.IsNullOrWhiteSpace(request.DeductionPeriodicity) ? "QUINCENAL" : request.DeductionPeriodicity.Trim(),
            LoanType = string.IsNullOrWhiteSpace(request.LoanType) ? "ORDINARIO" : request.LoanType.Trim(),
            LoanDateUtc = now,
            MaturityDateUtc = now.AddMonths(Math.Max(1, request.TermInstallmentsCount)),
            Status = "SOLICITADO",
            Notes = request.Notes,
            CreatedAtUtc = now,
            CreatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user
        };

        _context.SavingsLoans.Add(loan);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<SavingsLoanRequestRowWave04Dto>.Success(new SavingsLoanRequestRowWave04Dto(
            loan.Id, loan.LoanFolio, loan.SavingsAccountId, loan.EmployeeId, loan.EmployeeFullName,
            loan.PrincipalAmount, loan.InterestRatePercentage, loan.TotalInterestAmount,
            loan.TotalAmountPayable, loan.TermInstallmentsCount, loan.InstallmentAmount,
            loan.DeductionPeriodicity, loan.LoanType, loan.LoanDateUtc, loan.Status));
    }
}
