using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class AccountingBudgetAndXmlLedgerService
{
    public async Task<PagedResult<AccountingAnnualBudgetDto>> GetAnnualBudgetsAsync(int companyId, int page, int pageSize, int? fiscalYear = null, string? search = null, CancellationToken ct = default)
    {
        await EnsureSeedDataAsync(companyId, ct);

        var query = _db.AccountingAnnualBudgets.IgnoreQueryFilters()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted);

        if (fiscalYear.HasValue)
            query = query.Where(x => x.FiscalYear == fiscalYear.Value);

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(x => x.AccountCode.Contains(search) || x.AccountName.Contains(search) || x.CostCenterCode.Contains(search));

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(x => x.FiscalYear)
            .ThenBy(x => x.AccountCode)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => MapBudget(x))
            .ToListAsync(ct);

        return PagedResult<AccountingAnnualBudgetDto>.Create(items, total, page, pageSize);
    }

    public async Task<Result<AccountingAnnualBudgetDto>> CreateAnnualBudgetAsync(CreateAccountingAnnualBudgetDto dto, CancellationToken ct = default)
    {
        await EnsureSeedDataAsync(dto.CompanyId, ct);
        var policy = _policyProvider.GetPolicy<IAccountingBudgetAndXmlLedgerPolicy>(dto.CompanyId);

        var totalAnnual = Math.Round(dto.MonthlyBaseBudget * 12m, 2);

        if (!policy.ValidateBudgetOverrun(totalAnnual, dto.ExecutedAmountYtd, out var errorMsg))
            return Result<AccountingAnnualBudgetDto>.Failure(errorMsg!);

        var remaining = totalAnnual - dto.ExecutedAmountYtd;
        var pct = totalAnnual > 0 ? Math.Round((dto.ExecutedAmountYtd / totalAnnual) * 100m, 2) : 0m;

        var entity = new AccountingAnnualBudget
        {
            CompanyId = dto.CompanyId,
            FiscalYear = dto.FiscalYear,
            AccountId = dto.AccountId > 0 ? dto.AccountId : Random.Shared.Next(10000, 99999),
            AccountCode = dto.AccountCode.Trim().ToUpperInvariant(),
            AccountName = dto.AccountName.Trim(),
            CostCenterCode = dto.CostCenterCode.Trim().ToUpperInvariant(),
            JanuaryBudget = dto.MonthlyBaseBudget,
            FebruaryBudget = dto.MonthlyBaseBudget,
            MarchBudget = dto.MonthlyBaseBudget,
            AprilBudget = dto.MonthlyBaseBudget,
            MayBudget = dto.MonthlyBaseBudget,
            JuneBudget = dto.MonthlyBaseBudget,
            JulyBudget = dto.MonthlyBaseBudget,
            AugustBudget = dto.MonthlyBaseBudget,
            SeptemberBudget = dto.MonthlyBaseBudget,
            OctoberBudget = dto.MonthlyBaseBudget,
            NovemberBudget = dto.MonthlyBaseBudget,
            DecemberBudget = dto.MonthlyBaseBudget,
            TotalAnnualBudget = totalAnnual,
            ExecutedAmountYtd = dto.ExecutedAmountYtd,
            RemainingBudgetAmount = remaining,
            ExecutionPercentage = pct,
            Status = "ACTIVO",
            Notes = dto.Notes
        };

        await _db.AccountingAnnualBudgets.AddAsync(entity, ct);
        await LogAuditAsync(dto.CompanyId, nameof(AccountingAnnualBudget), entity.Id, "ALTA_PRESUPUESTO_ANUAL", $"Cuenta {entity.AccountCode} ({entity.CostCenterCode}) Total ${totalAnnual:N2}", ct);
        await _db.SaveChangesAsync(ct);

        return Result<AccountingAnnualBudgetDto>.Success(MapBudget(entity));
    }

    public async Task<PagedResult<AccountingPeriodBalanceRecordDto>> GetPeriodBalancesAsync(int companyId, int page, int pageSize, int? fiscalYear = null, int? fiscalMonth = null, CancellationToken ct = default)
    {
        await EnsureSeedDataAsync(companyId, ct);

        var query = _db.AccountingPeriodBalanceRecords.IgnoreQueryFilters()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted);

        if (fiscalYear.HasValue)
            query = query.Where(x => x.FiscalYear == fiscalYear.Value);
        if (fiscalMonth.HasValue)
            query = query.Where(x => x.FiscalMonth == fiscalMonth.Value);

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(x => x.FiscalYear)
            .ThenByDescending(x => x.FiscalMonth)
            .ThenBy(x => x.AccountCode)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new AccountingPeriodBalanceRecordDto(
                x.Id, x.CompanyId, x.FiscalYear, x.FiscalMonth, x.AccountId,
                x.AccountCode, x.AccountName, x.SatGroupCode, x.OpeningBalance,
                x.TotalDebits, x.TotalCredits, x.ClosingBalance, x.IsFiscalReconciled,
                x.PeriodLockStatus, x.LockedModulesList, x.CreatedAtUtc
            ))
            .ToListAsync(ct);

        return PagedResult<AccountingPeriodBalanceRecordDto>.Create(items, total, page, pageSize);
    }

    public async Task<Result<AccountingPeriodBalanceRecordDto>> UpdatePeriodBalanceAsync(CreateOrUpdatePeriodBalanceDto dto, CancellationToken ct = default)
    {
        await EnsureSeedDataAsync(dto.CompanyId, ct);
        var policy = _policyProvider.GetPolicy<IAccountingBudgetAndXmlLedgerPolicy>(dto.CompanyId);

        if (dto.PeriodLockStatus == "CERRADO_DEFINITIVO" && policy.RequiresStrictDoubleSignatureOnPeriodClose() && string.IsNullOrWhiteSpace(dto.AuthorizedBySupervisor))
        {
            return Result<AccountingPeriodBalanceRecordDto>.Failure("La política contable estricta exige la firma del supervisor autorizador (AuthorizedBySupervisor) para el cierre definitivo del periodo.");
        }

        var closingBalance = Math.Round(dto.OpeningBalance + dto.TotalDebits - dto.TotalCredits, 2);

        var entity = new AccountingPeriodBalanceRecord
        {
            CompanyId = dto.CompanyId,
            FiscalYear = dto.FiscalYear,
            FiscalMonth = dto.FiscalMonth,
            AccountId = dto.AccountId > 0 ? dto.AccountId : 10201,
            AccountCode = dto.AccountCode.Trim(),
            AccountName = dto.AccountName.Trim(),
            SatGroupCode = dto.SatGroupCode.Trim(),
            OpeningBalance = dto.OpeningBalance,
            TotalDebits = dto.TotalDebits,
            TotalCredits = dto.TotalCredits,
            ClosingBalance = closingBalance,
            IsFiscalReconciled = true,
            PeriodLockStatus = dto.PeriodLockStatus,
            LockedModulesList = dto.LockedModulesList ?? string.Empty
        };

        await _db.AccountingPeriodBalanceRecords.AddAsync(entity, ct);
        await LogAuditAsync(dto.CompanyId, nameof(AccountingPeriodBalanceRecord), entity.Id, "CONTROL_PERIODO_SALDOS", $"Periodo {dto.FiscalYear}-{dto.FiscalMonth:D2} Cuenta {dto.AccountCode} Estatus {dto.PeriodLockStatus}", ct);
        await _db.SaveChangesAsync(ct);

        return Result<AccountingPeriodBalanceRecordDto>.Success(new AccountingPeriodBalanceRecordDto(
            entity.Id, entity.CompanyId, entity.FiscalYear, entity.FiscalMonth, entity.AccountId,
            entity.AccountCode, entity.AccountName, entity.SatGroupCode, entity.OpeningBalance,
            entity.TotalDebits, entity.TotalCredits, entity.ClosingBalance, entity.IsFiscalReconciled,
            entity.PeriodLockStatus, entity.LockedModulesList, entity.CreatedAtUtc
        ));
    }
}
