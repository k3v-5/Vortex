using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class EmployeeSavingsService
{
    public async Task<Result<LegacyPickActionResultWave07Dto>> EnrollEmployeeToSavingsWave07Async(
        int companyId, EnrollSavingsWorkerWave07Request request, string user = "system", CancellationToken cancellationToken = default)
    {
        var emp = await _context.Employees.AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == request.EmployeeId && e.CompanyId == companyId && !e.IsDeleted, cancellationToken);
        if (emp is null)
            return Result<LegacyPickActionResultWave07Dto>.Failure("Trabajador no encontrado.");

        var existing = await _context.EmployeeSavingsAccounts.AsNoTracking()
            .AnyAsync(a => a.CompanyId == companyId && a.EmployeeId == emp.Id && a.SavingsCycleId == request.SavingsCycleId && !a.IsDeleted, cancellationToken);
        if (existing)
            return Result<LegacyPickActionResultWave07Dto>.Failure("El trabajador ya se encuentra anexado a esta caja de ahorro.");

        var now = DateTime.UtcNow;
        var acct = new EmployeeSavingsAccount
        {
            CompanyId = companyId,
            AccountNumber = $"CA-{emp.EmployeeNumber}-{now:HHmmss}",
            EmployeeId = emp.Id,
            EmployeeFullName = emp.FullName,
            EmployeeRfc = emp.Rfc,
            EmployeePosition = emp.JobTitle,
            SavingsCycleId = request.SavingsCycleId,
            EnrollmentDateUtc = now,
            SavingsDeductionType = request.SavingsDeductionType.Trim(),
            ScheduledDeductionAmount = request.ScheduledDeductionAmount,
            Status = "ACTIVO",
            CreatedAtUtc = now,
            CreatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user
        };
        _context.EmployeeSavingsAccounts.Add(acct);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<LegacyPickActionResultWave07Dto>.Success(
            new LegacyPickActionResultWave07Dto(true, acct.Id, "Trabajador anexado a caja de ahorro correctamente."));
    }
}
