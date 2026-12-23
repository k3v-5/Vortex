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
    public async Task<IEnumerable<SavingsPeriodCycleDto>> GetSavingsCyclesAsync(int? companyId = null, string? status = null, CancellationToken cancellationToken = default)
    {
        var targetCompanyId = ResolveCompanyId(companyId);
        var query = _context.SavingsFundCycles.AsNoTracking().Where(c => c.CompanyId == targetCompanyId);

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(c => c.Status == status);
        }

        var cycles = await query.OrderByDescending(c => c.StartDateUtc).ToListAsync(cancellationToken);
        var result = new List<SavingsPeriodCycleDto>();

        foreach (var c in cycles)
        {
            var enrolledCount = await _context.EmployeeSavingsAccounts.CountAsync(a => a.SavingsCycleId == c.Id && a.CompanyId == targetCompanyId, cancellationToken);
            var totalFund = await _context.EmployeeSavingsAccounts.Where(a => a.SavingsCycleId == c.Id && a.CompanyId == targetCompanyId).SumAsync(a => (decimal?)a.TotalAccumulatedSavings, cancellationToken) ?? 0m;

            result.Add(new SavingsPeriodCycleDto(
                c.Id,
                c.CompanyId,
                c.CycleCode,
                c.CycleName,
                c.StartDateUtc,
                c.EndDateUtc,
                c.SettlementDateUtc,
                c.MaxMonthlySavingsAmount,
                c.AnnualLoanInterestRatePercentage,
                c.Status,
                c.PresidentUserId,
                c.TreasurerUserId,
                c.CommissionerUserId,
                enrolledCount,
                totalFund,
                c.Notes
            ));
        }

        return result;
    }

    public async Task<SavingsPeriodCycleDto?> GetSavingsCycleByIdAsync(int id, int? companyId = null, CancellationToken cancellationToken = default)
    {
        var targetCompanyId = ResolveCompanyId(companyId);
        var c = await _context.SavingsFundCycles.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == targetCompanyId, cancellationToken);
        if (c == null) return null;

        var enrolledCount = await _context.EmployeeSavingsAccounts.CountAsync(a => a.SavingsCycleId == c.Id && a.CompanyId == targetCompanyId, cancellationToken);
        var totalFund = await _context.EmployeeSavingsAccounts.Where(a => a.SavingsCycleId == c.Id && a.CompanyId == targetCompanyId).SumAsync(a => (decimal?)a.TotalAccumulatedSavings, cancellationToken) ?? 0m;

        return new SavingsPeriodCycleDto(
            c.Id,
            c.CompanyId,
            c.CycleCode,
            c.CycleName,
            c.StartDateUtc,
            c.EndDateUtc,
            c.SettlementDateUtc,
            c.MaxMonthlySavingsAmount,
            c.AnnualLoanInterestRatePercentage,
            c.Status,
            c.PresidentUserId,
            c.TreasurerUserId,
            c.CommissionerUserId,
            enrolledCount,
            totalFund,
            c.Notes
        );
    }

    public async Task<SavingsPeriodCycleDto> CreateSavingsCycleAsync(CreateSavingsPeriodCycleRequest request, int? companyId = null, CancellationToken cancellationToken = default)
    {
        var validation = await _createCycleValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            throw new ValidationException(validation.Errors);

        var targetCompanyId = ResolveCompanyId(companyId);

        var cycle = new SavingsFundCycle
        {
            CompanyId = targetCompanyId,
            CycleCode = request.CycleCode.Trim().ToUpperInvariant(),
            CycleName = request.CycleName.Trim(),
            StartDateUtc = request.StartDateUtc,
            EndDateUtc = request.EndDateUtc,
            SettlementDateUtc = request.SettlementDateUtc,
            MaxMonthlySavingsAmount = request.MaxMonthlySavingsAmount,
            AnnualLoanInterestRatePercentage = request.AnnualLoanInterestRatePercentage,
            Status = "ACTIVO",
            PresidentUserId = request.PresidentUserId,
            TreasurerUserId = request.TreasurerUserId,
            CommissionerUserId = request.CommissionerUserId,
            Notes = request.Notes
        };

        _context.SavingsFundCycles.Add(cycle);

        var policy = SavingsAndCafeteriaPolicyFactory.GetPolicy(targetCompanyId);
        await LogAuditAsync(targetCompanyId, "SavingsFundCycle", cycle.Id, "CREATE_CYCLE", null, cycle, policy, cancellationToken);

        await _context.SaveChangesAsync(cancellationToken);

        return new SavingsPeriodCycleDto(
            cycle.Id,
            cycle.CompanyId,
            cycle.CycleCode,
            cycle.CycleName,
            cycle.StartDateUtc,
            cycle.EndDateUtc,
            cycle.SettlementDateUtc,
            cycle.MaxMonthlySavingsAmount,
            cycle.AnnualLoanInterestRatePercentage,
            cycle.Status,
            cycle.PresidentUserId,
            cycle.TreasurerUserId,
            cycle.CommissionerUserId,
            0,
            0m,
            cycle.Notes
        );
    }

    public async Task<int> EnrollAllEmployeesToCycleAsync(EnrollAllEmployeesToSavingsCycleRequest request, int? companyId = null, CancellationToken cancellationToken = default)
    {
        var targetCompanyId = ResolveCompanyId(companyId);
        var cycle = await _context.SavingsFundCycles
            .FirstOrDefaultAsync(c => c.Id == request.SavingsCycleId && c.CompanyId == targetCompanyId, cancellationToken);
        if (cycle == null)
            throw new KeyNotFoundException($"Ciclo de caja de ahorro #{request.SavingsCycleId} no encontrado.");

        var existingEmployees = await _context.EmployeeSavingsAccounts
            .Where(a => a.SavingsCycleId == cycle.Id && a.CompanyId == targetCompanyId)
            .Select(a => a.EmployeeId)
            .ToListAsync(cancellationToken);

        var activeEmployees = await _context.Employees
            .Where(e => e.CompanyId == targetCompanyId && e.Status == "ACTIVO" && !existingEmployees.Contains(e.Id))
            .ToListAsync(cancellationToken);

        int count = 0;
        foreach (var emp in activeEmployees)
        {
            count++;
            var account = new EmployeeSavingsAccount
            {
                CompanyId = targetCompanyId,
                AccountNumber = $"CTA-{cycle.CycleCode}-{emp.EmployeeNumber}",
                EmployeeId = emp.Id,
                EmployeeFullName = !string.IsNullOrEmpty(emp.FullName) ? emp.FullName : $"{emp.FirstName} {emp.LastName}".Trim(),
                EmployeeRfc = emp.Rfc ?? string.Empty,
                EmployeePosition = emp.JobTitle ?? "OPERADOR",
                SavingsCycleId = cycle.Id,
                EnrollmentDateUtc = DateTime.UtcNow,
                SavingsDeductionType = request.SavingsDeductionType,
                ScheduledDeductionAmount = request.SavingsDeductionType == "PORCENTAJE_SUELDO" ? request.DefaultSavingsPercentage : request.DefaultFixedAmount,
                TotalAccumulatedSavings = 0m,
                TotalAccumulatedInterest = 0m,
                TotalLoansBorrowed = 0m,
                CurrentOutstandingLoanBalance = 0m,
                Status = "ACTIVO",
                Notes = "Afiliación masiva automática"
            };

            _context.EmployeeSavingsAccounts.Add(account);
        }

        var policy = SavingsAndCafeteriaPolicyFactory.GetPolicy(targetCompanyId);
        await LogAuditAsync(targetCompanyId, "EmployeeSavingsAccount", cycle.Id, "BULK_ENROLL_ALL_EMPLOYEES", null, new { AddedCount = count }, policy, cancellationToken);

        await _context.SaveChangesAsync(cancellationToken);
        return count;
    }

}
