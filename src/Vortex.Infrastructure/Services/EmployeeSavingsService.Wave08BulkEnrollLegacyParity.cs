using System;
using System.Collections.Generic;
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
    public async Task<Result<BulkEnrollSavingsWorkersWave08Response>> BulkEnrollActiveWorkersWave08Async(
        int companyId, BulkEnrollSavingsWorkersWave08Request request, string user = "system", CancellationToken ct = default)
    {
        var cycle = await _context.SavingsFundCycles
            .FirstOrDefaultAsync(c => c.Id == request.SavingsCycleId && c.CompanyId == companyId && !c.IsDeleted, ct);
        if (cycle == null)
            return Result<BulkEnrollSavingsWorkersWave08Response>.Failure("Periodo de caja de ahorro no encontrado.", "CYCLE_NOT_FOUND");

        var activeEmployees = await _context.Employees
            .AsNoTracking()
            .Where(e => e.CompanyId == companyId && !e.IsDeleted && e.Status == "ACTIVO")
            .ToListAsync(ct);

        var existingIds = (await _context.EmployeeSavingsAccounts
            .AsNoTracking()
            .Where(a => a.CompanyId == companyId && a.SavingsCycleId == cycle.Id && !a.IsDeleted)
            .Select(a => a.EmployeeId)
            .ToListAsync(ct)).ToHashSet();

        var now = DateTime.UtcNow;
        var enrolled = 0;
        var skipped = 0;

        foreach (var emp in activeEmployees)
        {
            if (existingIds.Contains(emp.Id))
            {
                skipped++;
                continue;
            }

            _context.EmployeeSavingsAccounts.Add(new EmployeeSavingsAccount
            {
                CompanyId = companyId,
                AccountNumber = $"CA-{cycle.Id}-{emp.EmployeeNumber}",
                EmployeeId = emp.Id,
                EmployeeFullName = emp.FullName,
                EmployeeRfc = emp.Rfc,
                EmployeePosition = emp.JobTitle,
                SavingsCycleId = cycle.Id,
                EnrollmentDateUtc = now,
                SavingsDeductionType = request.SavingsDeductionType,
                ScheduledDeductionAmount = request.DefaultDeductionAmount,
                Status = "ACTIVO",
                CreatedAtUtc = now,
                CreatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user
            });
            enrolled++;
        }

        if (enrolled > 0)
            await _context.SaveChangesAsync(ct);

        return Result<BulkEnrollSavingsWorkersWave08Response>.Success(
            new BulkEnrollSavingsWorkersWave08Response(cycle.Id, enrolled, skipped));
    }

    public async Task<Result<IReadOnlyList<SavingsWorkerPeriodDto>>> GetWorkerSavingsPeriodsWave08Async(
        int companyId, int? employeeId = null, CancellationToken ct = default)
    {
        var cycles = await _context.SavingsFundCycles
            .AsNoTracking()
            .Where(c => c.CompanyId == companyId && !c.IsDeleted)
            .OrderByDescending(c => c.StartDateUtc)
            .ToListAsync(ct);

        var accountsQuery = _context.EmployeeSavingsAccounts
            .AsNoTracking()
            .Where(a => a.CompanyId == companyId && !a.IsDeleted);

        if (employeeId.HasValue && employeeId.Value > 0)
            accountsQuery = accountsQuery.Where(a => a.EmployeeId == employeeId.Value);

        var accountCycleIds = await accountsQuery
            .Select(a => a.SavingsCycleId)
            .ToListAsync(ct);

        var counts = accountCycleIds
            .GroupBy(id => id)
            .ToDictionary(g => g.Key, g => g.Count());

        var result = cycles.Select(c => new SavingsWorkerPeriodDto(
            c.Id, c.CycleCode, c.CycleName,
            counts.GetValueOrDefault(c.Id, 0),
            string.Equals(c.Status, "ACTIVO", StringComparison.OrdinalIgnoreCase))).ToList();

        return Result<IReadOnlyList<SavingsWorkerPeriodDto>>.Success(result);
    }
}
