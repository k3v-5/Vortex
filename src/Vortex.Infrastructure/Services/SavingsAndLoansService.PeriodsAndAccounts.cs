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
    #region Periodos de Caja de Ahorro

    public async Task<Result<List<SavingsPeriodDto>>> GetPeriodsAsync(int companyId, CancellationToken ct = default)
    {
        try
        {
            var periods = await _dbContext.SavingsFundCycles
                .AsNoTracking()
                .Where(p => p.CompanyId == companyId && !p.IsDeleted)
                .OrderByDescending(p => p.StartDateUtc)
                .Select(p => new SavingsPeriodDto(
                    p.Id,
                    p.CompanyId,
                    p.CycleCode,
                    p.CycleName,
                    p.StartDateUtc,
                    p.EndDateUtc,
                    p.SettlementDateUtc,
                    p.MaxMonthlySavingsAmount,
                    p.AnnualLoanInterestRatePercentage,
                    p.Status))
                .ToListAsync(ct);

            return Result<List<SavingsPeriodDto>>.Success(periods);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar los periodos de caja de ahorro para empresa {CompanyId}", companyId);
            return Result<List<SavingsPeriodDto>>.Failure($"Error al consultar periodos: {ex.Message}");
        }
    }

    public async Task<Result<SavingsPeriodDto>> CreateOrUpdatePeriodAsync(
        CreateOrUpdateSavingsPeriodRequest request,
        int companyId,
        string user,
        CancellationToken ct = default)
    {
        try
        {
            SavingsFundCycle? entity;
            if (request.Id.HasValue && request.Id.Value > 0)
            {
                entity = await _dbContext.SavingsFundCycles
                    .FirstOrDefaultAsync(p => p.Id == request.Id.Value && p.CompanyId == companyId && !p.IsDeleted, ct);

                if (entity == null)
                    return Result<SavingsPeriodDto>.Failure("El periodo especificado no existe o fue eliminado.");

                entity.CycleCode = request.PeriodCode.Trim().ToUpperInvariant();
                entity.CycleName = request.Description.Trim();
                entity.StartDateUtc = request.StartDate;
                entity.EndDateUtc = request.EndDate;
                entity.SettlementDateUtc = request.SettlementDate;
                entity.MaxMonthlySavingsAmount = request.MaxMonthlySavingsAmount;
                entity.AnnualLoanInterestRatePercentage = request.AnnualInterestRate;
                entity.Status = request.Status.Trim().ToUpperInvariant();
                entity.UpdatedAtUtc = DateTime.UtcNow;
                entity.UpdatedBy = user;
            }
            else
            {
                entity = new SavingsFundCycle
                {
                    CompanyId = companyId,
                    CycleCode = request.PeriodCode.Trim().ToUpperInvariant(),
                    CycleName = request.Description.Trim(),
                    StartDateUtc = request.StartDate,
                    EndDateUtc = request.EndDate,
                    SettlementDateUtc = request.SettlementDate,
                    MaxMonthlySavingsAmount = request.MaxMonthlySavingsAmount,
                    AnnualLoanInterestRatePercentage = request.AnnualInterestRate,
                    Status = string.IsNullOrWhiteSpace(request.Status) ? "ACTIVO" : request.Status.Trim().ToUpperInvariant(),
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = user
                };
                _dbContext.SavingsFundCycles.Add(entity);
            }

            await _dbContext.SaveChangesAsync(ct);

            var dto = new SavingsPeriodDto(
                entity.Id,
                entity.CompanyId,
                entity.CycleCode,
                entity.CycleName,
                entity.StartDateUtc,
                entity.EndDateUtc,
                entity.SettlementDateUtc,
                entity.MaxMonthlySavingsAmount,
                entity.AnnualLoanInterestRatePercentage,
                entity.Status);

            return Result<SavingsPeriodDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al guardar el periodo de caja de ahorro para empresa {CompanyId}", companyId);
            return Result<SavingsPeriodDto>.Failure($"Error al guardar periodo: {ex.Message}");
        }
    }

    #endregion

    #region Cuentas de Trabajadores

    public async Task<Result<List<SavingsWorkerAccountDto>>> GetWorkerAccountsAsync(
        int companyId,
        int? periodId = null,
        CancellationToken ct = default)
    {
        try
        {
            var query = _dbContext.EmployeeSavingsAccounts
                .AsNoTracking()
                .Where(a => a.CompanyId == companyId && !a.IsDeleted);

            if (periodId.HasValue && periodId.Value > 0)
                query = query.Where(a => a.SavingsCycleId == periodId.Value);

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
            _logger.LogError(ex, "Error al consultar cuentas de trabajadores para empresa {CompanyId}", companyId);
            return Result<List<SavingsWorkerAccountDto>>.Failure($"Error al consultar cuentas: {ex.Message}");
        }
    }

    public async Task<Result<SavingsWorkerAccountDto>> EnrollWorkerAsync(
        EnrollWorkerSavingsRequest request,
        int companyId,
        string user,
        CancellationToken ct = default)
    {
        try
        {
            var cycle = await _dbContext.SavingsFundCycles
                .FirstOrDefaultAsync(c => c.Id == request.SavingsPeriodId && c.CompanyId == companyId && !c.IsDeleted, ct);

            if (cycle != null && string.Equals(cycle.Status, "CERRADA", StringComparison.OrdinalIgnoreCase))
            {
                return Result<SavingsWorkerAccountDto>.Failure("El periodo de caja de ahorro se encuentra CERRADA y no permite agregar trabajadores.");
            }

            if (cycle != null && cycle.MaxMonthlySavingsAmount > 0 && request.BiweeklyContributionAmount > cycle.MaxMonthlySavingsAmount)
            {
                return Result<SavingsWorkerAccountDto>.Failure("Favor de Verificar el Importe de Ahorro por evento.");
            }

            var policy = _policyProvider.GetPolicy<ISavingsAndLoansPolicy>(companyId);
            if (!policy.ValidateBiweeklyContribution(request.BiweeklyContributionAmount, request.WorkerSalary, out var policyError))
            {
                return Result<SavingsWorkerAccountDto>.Failure(policyError);
            }

            EmployeeSavingsAccount? entity;
            if (request.Id.HasValue && request.Id.Value > 0)
            {
                entity = await _dbContext.EmployeeSavingsAccounts
                    .FirstOrDefaultAsync(a => a.Id == request.Id.Value && a.CompanyId == companyId && !a.IsDeleted, ct);

                if (entity == null)
                    return Result<SavingsWorkerAccountDto>.Failure("La cuenta del trabajador especificada no existe.");

                if (entity.Status == "AUTORIZADO")
                    return Result<SavingsWorkerAccountDto>.Failure("El registro ya se encuentra autorizado y no permite modificaciones.");

                entity.ScheduledDeductionAmount = request.BiweeklyContributionAmount;
                entity.UpdatedAtUtc = DateTime.UtcNow;
                entity.UpdatedBy = user;
            }
            else
            {
                var existing = await _dbContext.EmployeeSavingsAccounts
                    .AnyAsync(a => a.CompanyId == companyId && a.SavingsCycleId == request.SavingsPeriodId && a.EmployeeId == request.WorkerId && !a.IsDeleted, ct);

                if (existing)
                    return Result<SavingsWorkerAccountDto>.Failure("El trabajador ya cuenta con una cuenta activa en este periodo de caja de ahorro.");

                entity = new EmployeeSavingsAccount
                {
                    CompanyId = companyId,
                    SavingsCycleId = request.SavingsPeriodId,
                    EmployeeId = request.WorkerId,
                    AccountNumber = request.WorkerNumber.Trim(),
                    EmployeeFullName = request.WorkerFullName.Trim(),
                    EnrollmentDateUtc = DateTime.UtcNow,
                    ScheduledDeductionAmount = request.BiweeklyContributionAmount,
                    TotalAccumulatedSavings = 0m,
                    TotalAccumulatedInterest = 0m,
                    TotalLoansBorrowed = 0m,
                    CurrentOutstandingLoanBalance = 0m,
                    Status = "ACTIVO",
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = user
                };
                _dbContext.EmployeeSavingsAccounts.Add(entity);
            }

            await _dbContext.SaveChangesAsync(ct);

            var dto = new SavingsWorkerAccountDto(
                entity.Id,
                entity.CompanyId,
                entity.SavingsCycleId,
                entity.EmployeeId,
                entity.AccountNumber,
                entity.EmployeeFullName,
                entity.EnrollmentDateUtc,
                entity.ScheduledDeductionAmount,
                entity.TotalAccumulatedSavings,
                0m,
                entity.TotalAccumulatedInterest,
                entity.TotalAccumulatedSavings,
                entity.Status,
                request.BeneficiaryName,
                request.BeneficiaryRelationship);

            return Result<SavingsWorkerAccountDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al afiliar trabajador a caja de ahorro en empresa {CompanyId}", companyId);
            return Result<SavingsWorkerAccountDto>.Failure($"Error al registrar afiliación: {ex.Message}");
        }
    }

    public async Task<Result<SavingsWorkerAccountDto>> AuthorizeWorkerAccountAsync(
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
                return Result<SavingsWorkerAccountDto>.Failure("La cuenta del trabajador especificada no existe.");

            if (entity.Status == "AUTORIZADO")
                return Result<SavingsWorkerAccountDto>.Failure("El registro ya se encuentra previamente autorizado.");

            entity.Status = "AUTORIZADO";
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = user;

            await _dbContext.SaveChangesAsync(ct);

            var dto = new SavingsWorkerAccountDto(
                entity.Id,
                entity.CompanyId,
                entity.SavingsCycleId,
                entity.EmployeeId,
                entity.AccountNumber,
                entity.EmployeeFullName,
                entity.EnrollmentDateUtc,
                entity.ScheduledDeductionAmount,
                entity.TotalAccumulatedSavings,
                0m,
                entity.TotalAccumulatedInterest,
                entity.TotalAccumulatedSavings,
                entity.Status,
                null,
                null);

            return Result<SavingsWorkerAccountDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al autorizar cuenta de caja de ahorro {AccountId} para empresa {CompanyId}", accountId, companyId);
            return Result<SavingsWorkerAccountDto>.Failure($"Error al autorizar cuenta: {ex.Message}");
        }
    }


    #endregion
}
