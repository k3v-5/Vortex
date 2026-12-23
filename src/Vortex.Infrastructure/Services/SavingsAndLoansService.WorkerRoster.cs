using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.SavingsAndLoans.DTOs;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class SavingsAndLoansService
{
    public async Task<Result<SavingsPeriodDto>> GetDefaultPeriodAsync(int companyId, CancellationToken ct = default)
    {
        try
        {
            var period = await _dbContext.SavingsFundCycles
                .AsNoTracking()
                .Where(p => p.CompanyId == companyId && !p.IsDeleted && p.Status == "ACTIVO")
                .OrderByDescending(p => p.StartDateUtc)
                .FirstOrDefaultAsync(ct)
                ?? await _dbContext.SavingsFundCycles
                    .AsNoTracking()
                    .Where(p => p.CompanyId == companyId && !p.IsDeleted)
                    .OrderByDescending(p => p.StartDateUtc)
                    .FirstOrDefaultAsync(ct);

            if (period == null)
                return Result<SavingsPeriodDto>.Failure("No existe un periodo de caja de ahorro configurado.");

            return Result<SavingsPeriodDto>.Success(new SavingsPeriodDto(
                period.Id,
                period.CompanyId,
                period.CycleCode,
                period.CycleName,
                period.StartDateUtc,
                period.EndDateUtc,
                period.SettlementDateUtc,
                period.MaxMonthlySavingsAmount,
                period.AnnualLoanInterestRatePercentage,
                period.Status));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar el periodo predeterminado de caja de ahorro para empresa {CompanyId}", companyId);
            return Result<SavingsPeriodDto>.Failure($"Error al consultar periodo predeterminado: {ex.Message}");
        }
    }

    public async Task<Result<List<SavingsWorkerAccountDto>>> GetWorkerAccountsByStatusAsync(
        int companyId,
        int? periodId,
        string? statusFilter,
        CancellationToken ct = default)
    {
        try
        {
            var query = _dbContext.EmployeeSavingsAccounts
                .AsNoTracking()
                .Where(a => a.CompanyId == companyId && !a.IsDeleted);

            if (periodId.HasValue && periodId.Value > 0)
                query = query.Where(a => a.SavingsCycleId == periodId.Value);

            if (!string.IsNullOrWhiteSpace(statusFilter) &&
                !string.Equals(statusFilter.Trim(), "TODOS", StringComparison.OrdinalIgnoreCase))
            {
                var normalizedStatus = statusFilter.Trim().ToUpperInvariant();
                query = query.Where(a => a.Status == normalizedStatus);
            }

            var accounts = await query
                .OrderBy(a => a.EmployeeFullName)
                .Select(a => new SavingsWorkerAccountDto(
                    a.Id,
                    a.CompanyId,
                    a.SavingsCycleId,
                    a.EmployeeId,
                    a.AccountNumber,
                    a.EmployeeFullName,
                    a.EnrollmentDateUtc,
                    a.ScheduledDeductionAmount,
                    a.TotalAccumulatedSavings,
                    0m,
                    a.TotalAccumulatedInterest,
                    a.TotalAccumulatedSavings,
                    a.Status,
                    null,
                    null))
                .ToListAsync(ct);

            return Result<List<SavingsWorkerAccountDto>>.Success(accounts);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al listar cuentas de trabajadores filtradas para empresa {CompanyId}", companyId);
            return Result<List<SavingsWorkerAccountDto>>.Failure($"Error al consultar cuentas de trabajadores: {ex.Message}");
        }
    }

    public async Task<Result<string>> DismissWorkerFromSavingsAsync(
        int accountId,
        int companyId,
        string user,
        CancellationToken ct = default)
    {
        try
        {
            var entity = await _dbContext.EmployeeSavingsAccounts
                .FirstOrDefaultAsync(a => a.Id == accountId && a.CompanyId == companyId && !a.IsDeleted, ct);

            if (entity == null)
                return Result<string>.Failure("El registro no fue Eliminado! intente mas tarde o llame a soporte por favor.");

            var cycle = await _dbContext.SavingsFundCycles
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == entity.SavingsCycleId && c.CompanyId == companyId && !c.IsDeleted, ct);

            if (cycle != null && string.Equals(cycle.Status, "CERRADA", StringComparison.OrdinalIgnoreCase))
                return Result<string>.Failure("El registro no fue Eliminado! intente mas tarde o llame a soporte por favor.");

            var hasActiveLoanBalance = entity.CurrentOutstandingLoanBalance > 0m ||
                await _dbContext.SavingsLoans.AnyAsync(
                    l => l.SavingsAccountId == accountId && l.CompanyId == companyId && !l.IsDeleted &&
                         l.Status != "PAGADO" && l.Status != "CANCELADO" &&
                         (l.TotalAmountPayable - l.TotalAmountPaid) > 0m,
                    ct);

            if (hasActiveLoanBalance)
                return Result<string>.Failure("El registro no fue Eliminado! intente mas tarde o llame a soporte por favor.");

            entity.Status = "BAJA";
            entity.IsDeleted = true;
            entity.DeletedAtUtc = DateTime.UtcNow;
            entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user;
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = entity.DeletedBy;

            await _dbContext.SaveChangesAsync(ct);
            return Result<string>.Success("El trabajador fue dado de baja de la caja de Ahorro!.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al dar de baja trabajador {AccountId} de caja de ahorro en empresa {CompanyId}", accountId, companyId);
            return Result<string>.Failure("El registro no fue Eliminado! intente mas tarde o llame a soporte por favor.");
        }
    }
}
