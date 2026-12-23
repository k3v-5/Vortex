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

public partial class GeneralLedgerService
{
    public async Task<Result<AccountingPeriodsAdminGridResponseDto>> ListAccountingPeriodsAdminLegacyAsync(
        int companyId,
        int? fiscalYear,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<AccountingPeriodsAdminGridResponseDto>.Failure("Empresa requerida.");

        int year = fiscalYear.GetValueOrDefault(DateTime.UtcNow.Year);
        if (year <= 0) year = DateTime.UtcNow.Year;

        var periods = await _dbContext.AccountingPeriods
            .AsNoTracking()
            .Where(p => p.CompanyId == companyId && p.FiscalYear == year)
            .OrderBy(p => p.EndDateUtc)
            .ThenBy(p => p.PeriodNumber)
            .ToListAsync(ct);

        var periodIds = periods.Select(p => p.Id).ToList();
        var controls = await _dbContext.AccountingPeriodLegacyControls
            .AsNoTracking()
            .Where(c => c.CompanyId == companyId && !c.IsDeleted && periodIds.Contains(c.AccountingPeriodId))
            .ToDictionaryAsync(c => c.AccountingPeriodId, ct);

        var nextYearFirst = await _dbContext.AccountingPeriods
            .AsNoTracking()
            .Where(p => p.CompanyId == companyId && p.FiscalYear > year)
            .OrderBy(p => p.StartDateUtc)
            .FirstOrDefaultAsync(ct);

        var journalEntries = await _dbContext.AccountingJournalEntries
            .AsNoTracking()
            .Where(e => e.CompanyId == companyId && !e.IsDeleted && e.FiscalYear == year)
            .ToListAsync(ct);

        var journalVouchers = await _dbContext.JournalVouchers
            .AsNoTracking()
            .Where(v => v.CompanyId == companyId && v.FiscalYear == year)
            .ToListAsync(ct);

        int activeAccountsCount = await _dbContext.AccountingAccounts
            .AsNoTracking()
            .CountAsync(a => a.CompanyId == companyId && a.Status == "ACTIVA", ct);

        if (activeAccountsCount == 0)
        {
            activeAccountsCount = await _dbContext.GeneralLedgerAccounts
                .AsNoTracking()
                .CountAsync(a => a.CompanyId == companyId && !a.IsDeleted && a.IsActive, ct);
        }

        var rows = new List<AccountingPeriodAdminSummaryRowDto>();
        for (int i = 0; i < periods.Count; i++)
        {
            var p = periods[i];
            controls.TryGetValue(p.Id, out var ctrl);
            var nextP = i + 1 < periods.Count ? periods[i + 1] : nextYearFirst;

            var pe = journalEntries.Where(e => e.FiscalMonth == p.PeriodNumber).ToList();
            var pv = journalVouchers.Where(v => v.PeriodNumber == p.PeriodNumber).ToList();

            int dr = pe.Count(e => e.EntryType == JournalEntryType.Diario && e.Status == JournalEntryStatus.Applied)
                + pv.Count(v => string.Equals(v.VoucherType, "DIARIO", StringComparison.OrdinalIgnoreCase) && v.Status == "APLICADA");
            int ing = pe.Count(e => e.EntryType == JournalEntryType.Ingreso && e.Status == JournalEntryStatus.Applied)
                + pv.Count(v => string.Equals(v.VoucherType, "INGRESO", StringComparison.OrdinalIgnoreCase) && v.Status == "APLICADA");
            int eg = pe.Count(e => e.EntryType == JournalEntryType.Egreso && e.Status == JournalEntryStatus.Applied)
                + pv.Count(v => string.Equals(v.VoucherType, "EGRESO", StringComparison.OrdinalIgnoreCase) && v.Status == "APLICADA");
            int applied = pe.Count(e => e.Status == JournalEntryStatus.Applied) + pv.Count(v => v.Status == "APLICADA");
            int cancelled = pe.Count(e => e.Status == JournalEntryStatus.Cancelled) + pv.Count(v => v.Status == "CANCELADA");
            int pending = pe.Count(e => e.Status == JournalEntryStatus.Draft)
                + pv.Count(v => v.Status == "BORRADOR" || v.Status == "PENDIENTE");
            int inProcess = pv.Count(v => v.Status == "EN_PROCESO");

            string normalizedStatus = string.Equals(p.Status, "CERRADO", StringComparison.OrdinalIgnoreCase) ? "Cerrado" : "Abierto";
            string? nextNormalized = nextP is null
                ? null
                : (string.Equals(nextP.Status, "CERRADO", StringComparison.OrdinalIgnoreCase) ? "Cerrado" : "Abierto");

            rows.Add(new AccountingPeriodAdminSummaryRowDto(
                p.Id,
                p.FiscalYear,
                p.PeriodNumber,
                p.EndDateUtc,
                normalizedStatus,
                dr,
                ing,
                eg,
                applied,
                cancelled,
                pending,
                inProcess,
                activeAccountsCount,
                nextNormalized,
                nextP?.FiscalYear,
                p.ClosedBy ?? p.ReopenedBy ?? ctrl?.OpenedBy,
                p.ClosedAtUtc ?? p.ReopenedAtUtc ?? ctrl?.OpenedAtUtc,
                ctrl?.RecalculatedBy,
                ctrl?.RecalculatedAtUtc));
        }

        return Result<AccountingPeriodsAdminGridResponseDto>.Success(new AccountingPeriodsAdminGridResponseDto(
            year,
            rows.Sum(r => r.PolizasDr),
            rows.Sum(r => r.PolizasIn),
            rows.Sum(r => r.PolizasEg),
            rows.Sum(r => r.Aplicadas),
            rows.Sum(r => r.Canceladas),
            rows.Sum(r => r.PendientesDeAplicar),
            rows.Sum(r => r.EnProceso),
            rows));
    }

    public async Task<Result<AccountingPeriodBalanceRecalcResultDto>> RecalculateAccountingPeriodBalancesLegacyAsync(
        int companyId,
        int periodId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<AccountingPeriodBalanceRecalcResultDto>.Failure("Empresa requerida.");

        var period = await _dbContext.AccountingPeriods
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.Id == periodId, ct);
        if (period is null)
            return Result<AccountingPeriodBalanceRecalcResultDto>.Failure("Período contable no encontrado.", "NOT_FOUND");

        string actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;

        var oldBalances = await _dbContext.AccountingPeriodRecalculatedBalanceRecords
            .Where(b => b.CompanyId == companyId && b.FiscalYear == period.FiscalYear && b.PeriodNumber == period.PeriodNumber && !b.IsDeleted)
            .ToListAsync(ct);

        foreach (var old in oldBalances)
        {
            old.IsDeleted = true;
            old.DeletedBy = actor;
            old.DeletedAtUtc = now;
        }

        var priorPeriodBalances = await _dbContext.AccountingPeriodRecalculatedBalanceRecords
            .AsNoTracking()
            .Where(b => b.CompanyId == companyId && !b.IsDeleted
                && (b.FiscalYear < period.FiscalYear || (b.FiscalYear == period.FiscalYear && b.PeriodNumber < period.PeriodNumber)))
            .ToListAsync(ct);

        var accounts = await _dbContext.AccountingAccounts
            .AsNoTracking()
            .Where(a => a.CompanyId == companyId && a.Status == "ACTIVA")
            .OrderBy(a => a.AccountNumber)
            .Select(a => new { a.Id, Code = a.AccountNumber })
            .ToListAsync(ct);

        if (accounts.Count == 0)
        {
            accounts = await _dbContext.GeneralLedgerAccounts
                .AsNoTracking()
                .Where(a => a.CompanyId == companyId && !a.IsDeleted && a.IsActive)
                .OrderBy(a => a.AccountCode)
                .Select(a => new { a.Id, Code = a.AccountCode })
                .ToListAsync(ct);
        }

        var appliedItems = await _dbContext.AccountingJournalEntryItems
            .AsNoTracking()
            .Include(i => i.JournalEntry)
            .Where(i => i.JournalEntry != null
                && i.JournalEntry.CompanyId == companyId
                && !i.JournalEntry.IsDeleted
                && i.JournalEntry.FiscalYear == period.FiscalYear
                && i.JournalEntry.FiscalMonth == period.PeriodNumber
                && i.JournalEntry.Status == JournalEntryStatus.Applied)
            .ToListAsync(ct);

        decimal sumDebits = 0m;
        decimal sumCredits = 0m;
        decimal sumClosing = 0m;

        foreach (var acct in accounts)
        {
            decimal opening = priorPeriodBalances
                .Where(b => b.AccountCode == acct.Code)
                .OrderByDescending(b => b.FiscalYear)
                .ThenByDescending(b => b.PeriodNumber)
                .Select(b => b.ClosingBalance)
                .FirstOrDefault();

            decimal debits = appliedItems.Where(i => i.AccountCode == acct.Code).Sum(i => i.Debit);
            decimal credits = appliedItems.Where(i => i.AccountCode == acct.Code).Sum(i => i.Credit);
            bool isDebitNature = acct.Code.StartsWith('1') || (!string.IsNullOrEmpty(acct.Code) && acct.Code[0] >= '5');
            decimal closing = isDebitNature ? opening + debits - credits : opening + credits - debits;

            sumDebits += debits;
            sumCredits += credits;
            sumClosing += closing;

            _dbContext.AccountingPeriodRecalculatedBalanceRecords.Add(new AccountingPeriodRecalculatedBalanceRecord
            {
                CompanyId = companyId,
                FiscalYear = period.FiscalYear,
                PeriodNumber = period.PeriodNumber,
                AccountId = acct.Id,
                AccountCode = acct.Code,
                OpeningBalance = opening,
                Debits = debits,
                Credits = credits,
                ClosingBalance = closing,
                RecalculatedAtUtc = now,
                CreatedBy = actor
            });
        }

        var ctrl = await _dbContext.AccountingPeriodLegacyControls
            .FirstOrDefaultAsync(c => c.CompanyId == companyId && c.AccountingPeriodId == period.Id && !c.IsDeleted, ct);
        if (ctrl is null)
        {
            ctrl = new AccountingPeriodLegacyControl
            {
                CompanyId = companyId,
                AccountingPeriodId = period.Id,
                RecalculatedAtUtc = now,
                RecalculatedBy = actor,
                CreatedBy = actor
            };
            _dbContext.AccountingPeriodLegacyControls.Add(ctrl);
        }
        else
        {
            ctrl.RecalculatedAtUtc = now;
            ctrl.RecalculatedBy = actor;
            ctrl.UpdatedBy = actor;
            ctrl.UpdatedAtUtc = now;
        }

        _dbContext.AccountingPeriodModuleAuditRecords.Add(new AccountingPeriodModuleAuditRecord
        {
            CompanyId = companyId,
            FiscalYear = period.FiscalYear,
            PeriodNumber = period.PeriodNumber,
            ActionType = "RECALCULAR_SALDOS",
            ModuleName = "CONTABILIDAD",
            Justification = $"Recálculo de saldos para {period.FiscalYear}-{period.PeriodNumber:D2}",
            ActorUser = actor,
            CreatedBy = actor
        });

        await _dbContext.SaveChangesAsync(ct);

        return Result<AccountingPeriodBalanceRecalcResultDto>.Success(new AccountingPeriodBalanceRecalcResultDto(
            period.Id, period.FiscalYear, period.PeriodNumber, accounts.Count, sumDebits, sumCredits, sumClosing, now));
    }

    public async Task<Result<AccountingPeriodAdminSummaryRowDto>> ToggleAccountingPeriodStatusLegacyAsync(
        int companyId,
        int periodId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<AccountingPeriodAdminSummaryRowDto>.Failure("Empresa requerida.");

        var period = await _dbContext.AccountingPeriods
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.Id == periodId, ct);
        if (period is null)
            return Result<AccountingPeriodAdminSummaryRowDto>.Failure("Período contable no encontrado.", "NOT_FOUND");

        string actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        bool isClosing = !string.Equals(period.Status, "CERRADO", StringComparison.OrdinalIgnoreCase);

        if (isClosing)
        {
            bool hasOpenModules = await _dbContext.AccountingPeriodModuleStatusRecords
                .AnyAsync(m => m.CompanyId == companyId && !m.IsDeleted
                    && m.FiscalYear == period.FiscalYear && m.PeriodNumber == period.PeriodNumber
                    && m.Status == "Abierto", ct);

            if (hasOpenModules)
                return Result<AccountingPeriodAdminSummaryRowDto>.Failure("El período no puede cerrarse, hay módulos abiertos, favor de verificar.", "OPEN_MODULES_EXIST");

            int unappliedEntries = await _dbContext.AccountingJournalEntries
                .CountAsync(e => e.CompanyId == companyId && !e.IsDeleted
                    && e.FiscalYear == period.FiscalYear && e.FiscalMonth == period.PeriodNumber
                    && e.Status == JournalEntryStatus.Draft, ct);

            if (unappliedEntries > 0)
                return Result<AccountingPeriodAdminSummaryRowDto>.Failure(
                    $"Existen {unappliedEntries} pólizas pendientes de aplicar en el período {period.PeriodNumber}/{period.FiscalYear}.", "UNPOSTED_VOUCHERS_EXIST");

            bool hasPriorOpen = await _dbContext.AccountingPeriods
                .AnyAsync(p => p.CompanyId == companyId && p.FiscalYear == period.FiscalYear && p.PeriodNumber < period.PeriodNumber && p.Status != "CERRADO", ct);

            if (hasPriorOpen)
                return Result<AccountingPeriodAdminSummaryRowDto>.Failure("No se puede cerrar el período porque existen períodos anteriores abiertos.", "PRIOR_PERIOD_OPEN");

            var recalcRes = await RecalculateAccountingPeriodBalancesLegacyAsync(companyId, period.Id, actor, ct);
            if (!recalcRes.IsSuccess)
                return Result<AccountingPeriodAdminSummaryRowDto>.Failure(recalcRes.Error ?? "Error al recalcular saldos.");

            period.Status = "CERRADO";
            period.ClosedBy = actor;
            period.ClosedAtUtc = DateTime.UtcNow;
        }
        else
        {
            bool hasNextClosed = await _dbContext.AccountingPeriods
                .AnyAsync(p => p.CompanyId == companyId && p.FiscalYear == period.FiscalYear && p.PeriodNumber > period.PeriodNumber && p.Status == "CERRADO", ct);

            if (hasNextClosed)
                return Result<AccountingPeriodAdminSummaryRowDto>.Failure("No se puede abrir el período porque un período posterior se encuentra cerrado.", "SUBSEQUENT_PERIOD_CLOSED");

            period.Status = "ABIERTO";
            period.ReopenedBy = actor;
            period.ReopenedAtUtc = DateTime.UtcNow;
        }

        _dbContext.AccountingPeriodModuleAuditRecords.Add(new AccountingPeriodModuleAuditRecord
        {
            CompanyId = companyId,
            FiscalYear = period.FiscalYear,
            PeriodNumber = period.PeriodNumber,
            ActionType = isClosing ? "PERIODO_CERRADO" : "PERIODO_ABIERTO",
            ModuleName = "CONTABILIDAD",
            Justification = isClosing ? "Cierre de período contable" : "Apertura de período contable",
            ActorUser = actor,
            CreatedBy = actor
        });

        await _dbContext.SaveChangesAsync(ct);

        var gridRes = await ListAccountingPeriodsAdminLegacyAsync(companyId, period.FiscalYear, ct);
        var updatedRow = gridRes.Value?.Rows.FirstOrDefault(r => r.PeriodId == period.Id);
        return updatedRow is not null
            ? Result<AccountingPeriodAdminSummaryRowDto>.Success(updatedRow)
            : Result<AccountingPeriodAdminSummaryRowDto>.Failure("No fue posible consultar el período actualizado.");
    }
}
