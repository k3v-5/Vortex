using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.GeneralLedger;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class GeneralLedgerService
{
    public async Task<Result<IReadOnlyList<AccountingAccountDto>>> GetAccountingAccountsAsync(
        int companyId,
        CancellationToken ct = default)
    {
        var list = await _dbContext.GeneralLedgerAccounts
            .AsNoTracking()
            .Where(a => a.CompanyId == companyId)
            .OrderBy(a => a.AccountCode)
            .Select(a => new AccountingAccountDto(
                a.Id,
                a.CompanyId,
                a.AccountCode,
                a.AccountName,
                a.ParentAccountCode,
                a.Level,
                a.Nature,
                a.Classification,
                a.IsPostable,
                a.SatGroupCode,
                a.SatGroupDescription,
                a.IsActive
            ))
            .ToListAsync(ct);

        return Result<IReadOnlyList<AccountingAccountDto>>.Success(list);
    }

    public async Task<Result<AccountingAccountDto>> CreateAccountingAccountAsync(
        CreateAccountingAccountCommand command,
        CancellationToken ct = default)
    {
        var val = await _createAccountValidator.ValidateAsync(command, ct);
        if (!val.IsValid)
            return Result<AccountingAccountDto>.Failure(string.Join(" ", val.Errors.Select(e => e.ErrorMessage)));

        var policy = _policyProvider.GetPolicy<IGeneralLedgerPolicy>(command.CompanyId);
        var satValidation = policy.ValidateSatGroupCode(command.SatGroupCode);
        if (!satValidation.IsSuccess)
            return Result<AccountingAccountDto>.Failure(satValidation.Error!);

        bool exists = await _dbContext.GeneralLedgerAccounts
            .AnyAsync(a => a.CompanyId == command.CompanyId && a.AccountCode == command.AccountCode.Trim(), ct);

        if (exists)
            return Result<AccountingAccountDto>.Failure($"La cuenta contable '{command.AccountCode}' ya existe en esta empresa.");

        var account = new GeneralLedgerAccount
        {
            CompanyId = command.CompanyId,
            AccountCode = command.AccountCode.Trim(),
            AccountName = command.AccountName.Trim(),
            ParentAccountCode = command.ParentAccountCode?.Trim(),
            Level = command.Level,
            Nature = command.Nature,
            Classification = command.Classification,
            IsPostable = command.IsPostable,
            SatGroupCode = command.SatGroupCode.Trim(),
            SatGroupDescription = command.SatGroupDescription?.Trim(),
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        _dbContext.GeneralLedgerAccounts.Add(account);
        await _dbContext.SaveChangesAsync(ct);

        return Result<AccountingAccountDto>.Success(new AccountingAccountDto(
            account.Id,
            account.CompanyId,
            account.AccountCode,
            account.AccountName,
            account.ParentAccountCode,
            account.Level,
            account.Nature,
            account.Classification,
            account.IsPostable,
            account.SatGroupCode,
            account.SatGroupDescription,
            account.IsActive
        ));
    }

    public async Task<Result<IReadOnlyList<AccountingPeriodDto>>> GetAccountingPeriodsAsync(
        int companyId,
        int? fiscalYear,
        CancellationToken ct = default)
    {
        var query = _dbContext.GeneralLedgerPeriods
            .AsNoTracking()
            .Where(p => p.CompanyId == companyId);

        if (fiscalYear.HasValue)
            query = query.Where(p => p.FiscalYear == fiscalYear.Value);

        var list = await query
            .OrderByDescending(p => p.FiscalYear)
            .ThenByDescending(p => p.FiscalMonth)
            .Select(p => new AccountingPeriodDto(
                p.Id,
                p.CompanyId,
                p.FiscalYear,
                p.FiscalMonth,
                p.StartDate,
                p.EndDate,
                p.Status,
                p.IsBankingClosed,
                p.IsAccountsPayableClosed,
                p.IsAccountsReceivableClosed,
                p.IsPayrollClosed,
                p.IsBillingClosed,
                p.ClosedAtUtc,
                p.ClosedByUser
            ))
            .ToListAsync(ct);

        return Result<IReadOnlyList<AccountingPeriodDto>>.Success(list);
    }

    public async Task<Result<AccountingPeriodDto>> UpdatePeriodStatusAndLocksAsync(
        UpdatePeriodStatusAndLocksCommand command,
        CancellationToken ct = default)
    {
        var val = await _updatePeriodValidator.ValidateAsync(command, ct);
        if (!val.IsValid)
            return Result<AccountingPeriodDto>.Failure(string.Join(" ", val.Errors.Select(e => e.ErrorMessage)));

        var period = await _dbContext.GeneralLedgerPeriods
            .FirstOrDefaultAsync(p => p.CompanyId == command.CompanyId &&
                                      p.FiscalYear == command.FiscalYear &&
                                      p.FiscalMonth == command.FiscalMonth, ct);

        if (period == null)
        {
            var startDate = new DateTime(command.FiscalYear, Math.Min(command.FiscalMonth, 12), 1);
            var endDate = startDate.AddMonths(1).AddDays(-1);

            period = new GeneralLedgerPeriod
            {
                CompanyId = command.CompanyId,
                FiscalYear = command.FiscalYear,
                FiscalMonth = command.FiscalMonth,
                StartDate = startDate,
                EndDate = endDate,
                Status = command.Status,
                IsBankingClosed = command.IsBankingClosed,
                IsAccountsPayableClosed = command.IsAccountsPayableClosed,
                IsAccountsReceivableClosed = command.IsAccountsReceivableClosed,
                IsPayrollClosed = command.IsPayrollClosed,
                IsBillingClosed = command.IsBillingClosed,
                ClosedAtUtc = command.Status == GeneralLedgerPeriodStatus.Closed ? DateTime.UtcNow : null,
                ClosedByUser = command.Status == GeneralLedgerPeriodStatus.Closed ? command.UpdatedByUser : null,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = command.UpdatedByUser
            };

            _dbContext.GeneralLedgerPeriods.Add(period);
        }
        else
        {
            period.Status = command.Status;
            period.IsBankingClosed = command.IsBankingClosed;
            period.IsAccountsPayableClosed = command.IsAccountsPayableClosed;
            period.IsAccountsReceivableClosed = command.IsAccountsReceivableClosed;
            period.IsPayrollClosed = command.IsPayrollClosed;
            period.IsBillingClosed = command.IsBillingClosed;
            period.UpdatedAtUtc = DateTime.UtcNow;
            period.UpdatedBy = command.UpdatedByUser;

            if (command.Status == GeneralLedgerPeriodStatus.Closed && period.ClosedAtUtc == null)
            {
                period.ClosedAtUtc = DateTime.UtcNow;
                period.ClosedByUser = command.UpdatedByUser;
            }
        }

        await _dbContext.SaveChangesAsync(ct);

        return Result<AccountingPeriodDto>.Success(new AccountingPeriodDto(
            period.Id,
            period.CompanyId,
            period.FiscalYear,
            period.FiscalMonth,
            period.StartDate,
            period.EndDate,
            period.Status,
            period.IsBankingClosed,
            period.IsAccountsPayableClosed,
            period.IsAccountsReceivableClosed,
            period.IsPayrollClosed,
            period.IsBillingClosed,
            period.ClosedAtUtc,
            period.ClosedByUser
        ));
    }

    public async Task<Result<IReadOnlyList<TrialBalanceAccountDto>>> GetTrialBalanceAsync(
        int companyId,
        int fiscalYear,
        int fiscalMonth,
        CancellationToken ct = default)
    {
        var accounts = await _dbContext.GeneralLedgerAccounts
            .AsNoTracking()
            .Where(a => a.CompanyId == companyId && a.IsActive)
            .OrderBy(a => a.AccountCode)
            .ToListAsync(ct);

        var appliedEntries = await _dbContext.AccountingJournalEntries
            .AsNoTracking()
            .Include(e => e.Items)
            .Where(e => e.CompanyId == companyId &&
                        e.FiscalYear == fiscalYear &&
                        e.Status == JournalEntryStatus.Applied)
            .ToListAsync(ct);

        var result = new List<TrialBalanceAccountDto>();

        foreach (var acc in accounts)
        {
            var prevItems = appliedEntries
                .Where(e => e.FiscalMonth < fiscalMonth)
                .SelectMany(e => e.Items)
                .Where(i => i.AccountCode.StartsWith(acc.AccountCode))
                .ToList();

            decimal initialDebits = prevItems.Sum(i => i.Debit);
            decimal initialCredits = prevItems.Sum(i => i.Credit);

            var currentItems = appliedEntries
                .Where(e => e.FiscalMonth == fiscalMonth)
                .SelectMany(e => e.Items)
                .Where(i => i.AccountCode.StartsWith(acc.AccountCode))
                .ToList();

            decimal periodDebits = currentItems.Sum(i => i.Debit);
            decimal periodCredits = currentItems.Sum(i => i.Credit);

            decimal finalDebit = 0;
            decimal finalCredit = 0;

            if (acc.Nature == AccountNature.Deudora)
            {
                decimal net = (initialDebits - initialCredits) + (periodDebits - periodCredits);
                if (net >= 0) finalDebit = net; else finalCredit = Math.Abs(net);
            }
            else
            {
                decimal net = (initialCredits - initialDebits) + (periodCredits - periodDebits);
                if (net >= 0) finalCredit = net; else finalDebit = Math.Abs(net);
            }

            result.Add(new TrialBalanceAccountDto(
                acc.AccountCode,
                acc.AccountName,
                acc.Level,
                initialDebits,
                initialCredits,
                periodDebits,
                periodCredits,
                finalDebit,
                finalCredit,
                acc.SatGroupCode
            ));
        }

        return Result<IReadOnlyList<TrialBalanceAccountDto>>.Success(result);
    }
}
