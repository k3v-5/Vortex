using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.GeneralLedger;
using Vortex.Common.Results;
using Vortex.Common.Security;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class GeneralLedgerService
{
    public async Task<Result<IReadOnlyList<JournalEntrySummaryDto>>> GetJournalEntriesAsync(
        int companyId,
        int? fiscalYear,
        int? fiscalMonth,
        JournalEntryType? entryType,
        CancellationToken ct = default)
    {
        var query = _dbContext.AccountingJournalEntries
            .AsNoTracking()
            .Where(e => e.CompanyId == companyId);

        if (fiscalYear.HasValue)
            query = query.Where(e => e.FiscalYear == fiscalYear.Value);

        if (fiscalMonth.HasValue)
            query = query.Where(e => e.FiscalMonth == fiscalMonth.Value);

        if (entryType.HasValue)
            query = query.Where(e => e.EntryType == entryType.Value);

        var list = await query
            .OrderByDescending(e => e.EntryDateUtc)
            .ThenByDescending(e => e.Id)
            .Select(e => new JournalEntrySummaryDto(
                e.Id,
                e.CompanyId,
                e.Folio,
                e.Series,
                e.EntryType,
                e.EntryDateUtc,
                e.FiscalYear,
                e.FiscalMonth,
                e.Concept,
                e.TotalDebits,
                e.TotalCredits,
                e.IsBalanced,
                e.Status,
                e.SourceModule,
                e.BeneficiaryName,
                e.CryptographicHash
            ))
            .ToListAsync(ct);

        return Result<IReadOnlyList<JournalEntrySummaryDto>>.Success(list);
    }

    public async Task<Result<JournalEntryDetailDto>> GetJournalEntryByIdAsync(
        int id,
        CancellationToken ct = default)
    {
        var entry = await _dbContext.AccountingJournalEntries
            .AsNoTracking()
            .Include(e => e.Items)
            .Include(e => e.Vouchers)
            .FirstOrDefaultAsync(e => e.Id == id, ct);

        if (entry == null)
            return Result<JournalEntryDetailDto>.Failure($"No se encontró la póliza contable con ID {id}.");

        var summary = new JournalEntrySummaryDto(
            entry.Id,
            entry.CompanyId,
            entry.Folio,
            entry.Series,
            entry.EntryType,
            entry.EntryDateUtc,
            entry.FiscalYear,
            entry.FiscalMonth,
            entry.Concept,
            entry.TotalDebits,
            entry.TotalCredits,
            entry.IsBalanced,
            entry.Status,
            entry.SourceModule,
            entry.BeneficiaryName,
            entry.CryptographicHash
        );

        var items = entry.Items.Select(i => new JournalEntryItemDto(
            i.Id,
            i.LineNumber,
            i.AccountCode,
            i.AccountName,
            i.CostCenterCode,
            i.Debit,
            i.Credit,
            i.Reference,
            i.LineConcept
        )).ToList();

        var vouchers = entry.Vouchers.Select(v => new JournalEntryVoucherDto(
            v.Id,
            v.FiscalUuid,
            v.IssuerRfc,
            v.ReceiverRfc,
            v.Amount,
            v.VoucherDateUtc,
            v.PaymentMethodSat
        )).ToList();

        return Result<JournalEntryDetailDto>.Success(new JournalEntryDetailDto(summary, items, vouchers));
    }

    public async Task<Result<JournalEntryDetailDto>> CreateJournalEntryAsync(
        CreateJournalEntryCommand command,
        CancellationToken ct = default)
    {
        var val = await _createEntryValidator.ValidateAsync(command, ct);
        if (!val.IsValid)
            return Result<JournalEntryDetailDto>.Failure(string.Join(" ", val.Errors.Select(e => e.ErrorMessage)));

        var policy = _policyProvider.GetPolicy<IGeneralLedgerPolicy>(command.CompanyId);

        var period = await _dbContext.GeneralLedgerPeriods
            .FirstOrDefaultAsync(p => p.CompanyId == command.CompanyId &&
                                      p.FiscalYear == command.FiscalYear &&
                                      p.FiscalMonth == command.FiscalMonth, ct);

        var periodValidation = policy.ValidatePeriodOperation(period, command.SourceModule ?? "General");
        if (!periodValidation.IsSuccess)
            return Result<JournalEntryDetailDto>.Failure(periodValidation.Error!);

        int count = await _dbContext.AccountingJournalEntries
            .CountAsync(e => e.CompanyId == command.CompanyId &&
                             e.FiscalYear == command.FiscalYear &&
                             e.FiscalMonth == command.FiscalMonth, ct);

        string series = string.IsNullOrWhiteSpace(command.Series)
            ? command.EntryType switch
            {
                JournalEntryType.Ingreso => "ING",
                JournalEntryType.Egreso => "EGR",
                JournalEntryType.Diario => "DR",
                _ => "PLZ"
            }
            : command.Series.Trim();

        string folio = $"{series}-{command.FiscalYear}{command.FiscalMonth:D2}-{(count + 1):D4}";

        decimal totalDebits = command.Items.Sum(i => i.Debit);
        decimal totalCredits = command.Items.Sum(i => i.Credit);

        var entry = new AccountingJournalEntry
        {
            CompanyId = command.CompanyId,
            Folio = folio,
            Series = series,
            EntryType = command.EntryType,
            EntryDateUtc = command.EntryDateUtc.Kind == DateTimeKind.Unspecified
                ? DateTime.SpecifyKind(command.EntryDateUtc, DateTimeKind.Utc)
                : command.EntryDateUtc.ToUniversalTime(),
            FiscalYear = command.FiscalYear,
            FiscalMonth = command.FiscalMonth,
            Concept = command.Concept.Trim(),
            TotalDebits = totalDebits,
            TotalCredits = totalCredits,
            Status = JournalEntryStatus.Draft,
            SourceModule = command.SourceModule,
            SourceEntityId = command.SourceEntityId,
            BeneficiaryName = command.BeneficiaryName,
            BankAccount = command.BankAccount,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        foreach (var itemReq in command.Items)
        {
            entry.Items.Add(new AccountingJournalEntryItem
            {
                LineNumber = itemReq.LineNumber,
                AccountCode = itemReq.AccountCode.Trim(),
                AccountName = itemReq.AccountName.Trim(),
                CostCenterCode = itemReq.CostCenterCode?.Trim(),
                Debit = itemReq.Debit,
                Credit = itemReq.Credit,
                Reference = itemReq.Reference?.Trim() ?? string.Empty,
                LineConcept = itemReq.LineConcept?.Trim() ?? string.Empty,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "SYSTEM"
            });
        }

        if (command.Vouchers != null)
        {
            foreach (var vReq in command.Vouchers)
            {
                entry.Vouchers.Add(new AccountingJournalEntryVoucher
                {
                    FiscalUuid = vReq.FiscalUuid.Trim().ToUpperInvariant(),
                    IssuerRfc = vReq.IssuerRfc.Trim().ToUpperInvariant(),
                    ReceiverRfc = vReq.ReceiverRfc.Trim().ToUpperInvariant(),
                    Amount = vReq.Amount,
                    VoucherDateUtc = vReq.VoucherDateUtc.ToUniversalTime(),
                    PaymentMethodSat = vReq.PaymentMethodSat,
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = "SYSTEM"
                });
            }
        }

        var policyValidation = policy.ValidateJournalEntryForApplication(entry);
        if (!policyValidation.IsSuccess)
            return Result<JournalEntryDetailDto>.Failure(policyValidation.Error!);

        entry.CryptographicHash = SecurityHelper.ComputeSha256Hash(
            $"{entry.CompanyId}|{entry.Folio}|{entry.TotalDebits}|{entry.TotalCredits}|{entry.CreatedAtUtc:O}");

        _dbContext.AccountingJournalEntries.Add(entry);
        await _dbContext.SaveChangesAsync(ct);

        return await GetJournalEntryByIdAsync(entry.Id, ct);
    }

    public async Task<Result<JournalEntrySummaryDto>> ApplyJournalEntryAsync(
        ApplyJournalEntryCommand command,
        CancellationToken ct = default)
    {
        var val = await _applyEntryValidator.ValidateAsync(command, ct);
        if (!val.IsValid)
            return Result<JournalEntrySummaryDto>.Failure(string.Join(" ", val.Errors.Select(e => e.ErrorMessage)));

        var entry = await _dbContext.AccountingJournalEntries
            .Include(e => e.Items)
            .Include(e => e.Vouchers)
            .FirstOrDefaultAsync(e => e.Id == command.JournalEntryId, ct);

        if (entry == null)
            return Result<JournalEntrySummaryDto>.Failure($"No se encontró la póliza con ID {command.JournalEntryId}.");

        if (entry.Status != JournalEntryStatus.Draft)
            return Result<JournalEntrySummaryDto>.Failure($"La póliza ya se encuentra en estatus {entry.Status} y no puede ser aplicada nuevamente.");

        var policy = _policyProvider.GetPolicy<IGeneralLedgerPolicy>(entry.CompanyId);
        var policyValidation = policy.ValidateJournalEntryForApplication(entry);
        if (!policyValidation.IsSuccess)
            return Result<JournalEntrySummaryDto>.Failure(policyValidation.Error!);

        entry.Status = JournalEntryStatus.Applied;
        entry.UpdatedAtUtc = DateTime.UtcNow;
        entry.UpdatedBy = command.AppliedByUser;

        await _dbContext.SaveChangesAsync(ct);

        return Result<JournalEntrySummaryDto>.Success(new JournalEntrySummaryDto(
            entry.Id,
            entry.CompanyId,
            entry.Folio,
            entry.Series,
            entry.EntryType,
            entry.EntryDateUtc,
            entry.FiscalYear,
            entry.FiscalMonth,
            entry.Concept,
            entry.TotalDebits,
            entry.TotalCredits,
            entry.IsBalanced,
            entry.Status,
            entry.SourceModule,
            entry.BeneficiaryName,
            entry.CryptographicHash
        ));
    }

    public async Task<Result<JournalEntrySummaryDto>> CancelJournalEntryAsync(
        CancelJournalEntryCommand command,
        CancellationToken ct = default)
    {
        var val = await _cancelEntryValidator.ValidateAsync(command, ct);
        if (!val.IsValid)
            return Result<JournalEntrySummaryDto>.Failure(string.Join(" ", val.Errors.Select(e => e.ErrorMessage)));

        var entry = await _dbContext.AccountingJournalEntries
            .FirstOrDefaultAsync(e => e.Id == command.JournalEntryId, ct);

        if (entry == null)
            return Result<JournalEntrySummaryDto>.Failure($"No se encontró la póliza con ID {command.JournalEntryId}.");

        if (entry.Status == JournalEntryStatus.Cancelled)
            return Result<JournalEntrySummaryDto>.Failure("La póliza ya se encuentra cancelada.");

        var policy = _policyProvider.GetPolicy<IGeneralLedgerPolicy>(entry.CompanyId);
        var period = await _dbContext.GeneralLedgerPeriods
            .FirstOrDefaultAsync(p => p.CompanyId == entry.CompanyId &&
                                      p.FiscalYear == entry.FiscalYear &&
                                      p.FiscalMonth == entry.FiscalMonth, ct);

        var periodValidation = policy.ValidatePeriodOperation(period, entry.SourceModule ?? "General");
        if (!periodValidation.IsSuccess)
            return Result<JournalEntrySummaryDto>.Failure(periodValidation.Error!);

        entry.Status = JournalEntryStatus.Cancelled;
        entry.CancellationReason = command.CancellationReason.Trim();
        entry.CancelledAtUtc = DateTime.UtcNow;
        entry.CancelledByUser = command.CancelledByUser;
        entry.UpdatedAtUtc = DateTime.UtcNow;
        entry.UpdatedBy = command.CancelledByUser;

        await _dbContext.SaveChangesAsync(ct);

        return Result<JournalEntrySummaryDto>.Success(new JournalEntrySummaryDto(
            entry.Id,
            entry.CompanyId,
            entry.Folio,
            entry.Series,
            entry.EntryType,
            entry.EntryDateUtc,
            entry.FiscalYear,
            entry.FiscalMonth,
            entry.Concept,
            entry.TotalDebits,
            entry.TotalCredits,
            entry.IsBalanced,
            entry.Status,
            entry.SourceModule,
            entry.BeneficiaryName,
            entry.CryptographicHash
        ));
    }
}
