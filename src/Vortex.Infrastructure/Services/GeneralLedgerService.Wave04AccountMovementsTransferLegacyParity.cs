using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.GeneralLedger.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class GeneralLedgerService
{
    public async Task<Result<AccountMovementsBrowserWave04ResponseDto>> GetAccountMovementsForTransferWave04Async(
        int companyId, string? accountCode = null, DateTime? fromUtc = null, DateTime? toUtc = null, CancellationToken ct = default)
    {
        var query = from item in _dbContext.AccountingJournalEntryItems.AsNoTracking()
                    join entry in _dbContext.AccountingJournalEntries.AsNoTracking() on item.AccountingJournalEntryId equals entry.Id
                    where !item.IsDeleted && !entry.IsDeleted && entry.CompanyId == companyId
                    select new { Item = item, Entry = entry };

        if (!string.IsNullOrWhiteSpace(accountCode))
        {
            var code = accountCode.Trim().ToLower();
            query = query.Where(x => x.Item.AccountCode.ToLower().Contains(code) || x.Item.AccountName.ToLower().Contains(code));
        }
        if (fromUtc.HasValue)
            query = query.Where(x => x.Entry.EntryDateUtc >= fromUtc.Value);
        if (toUtc.HasValue)
            query = query.Where(x => x.Entry.EntryDateUtc <= toUtc.Value);

        var rows = await query.OrderByDescending(x => x.Entry.EntryDateUtc).ThenBy(x => x.Item.LineNumber).Take(400)
            .Select(x => new AccountMovementLineWave04Dto(
                x.Item.Id, x.Entry.Id, x.Entry.Folio, x.Entry.EntryDateUtc,
                x.Entry.FiscalYear, x.Entry.FiscalMonth, x.Item.AccountCode,
                x.Item.AccountName, x.Item.CostCenterCode, x.Item.Debit,
                x.Item.Credit, x.Item.LineConcept))
            .ToListAsync(ct);

        return Result<AccountMovementsBrowserWave04ResponseDto>.Success(
            new AccountMovementsBrowserWave04ResponseDto(rows.Count, rows.Sum(r => r.Debit), rows.Sum(r => r.Credit), rows));
    }

    public async Task<Result<TransferAccountMovementsResultWave04Dto>> TransferAccountMovementsWave04Async(
        int companyId, TransferAccountMovementsWave04Request request, string user = "system", CancellationToken ct = default)
    {
        if (request.JournalEntryItemIds is null || request.JournalEntryItemIds.Count == 0)
            return Result<TransferAccountMovementsResultWave04Dto>.Failure("Debes seleccionar por lo menos un movimiento");
        if (string.IsNullOrWhiteSpace(request.TargetAccountCode))
            return Result<TransferAccountMovementsResultWave04Dto>.Failure("Debes seleccionar la cuenta contable destino.");

        var itemPairs = await (from item in _dbContext.AccountingJournalEntryItems
                               join entry in _dbContext.AccountingJournalEntries on item.AccountingJournalEntryId equals entry.Id
                               where !item.IsDeleted && !entry.IsDeleted && entry.CompanyId == companyId &&
                                     request.JournalEntryItemIds.Contains(item.Id)
                               select new { Item = item, entry.FiscalYear, entry.FiscalMonth })
                              .ToListAsync(ct);

        if (itemPairs.Count == 0)
            return Result<TransferAccountMovementsResultWave04Dto>.Failure("Debes seleccionar por lo menos un movimiento");

        var closedPeriods = await _dbContext.GeneralLedgerPeriods.AsNoTracking()
            .Where(p => p.CompanyId == companyId && !p.IsDeleted && p.Status == GeneralLedgerPeriodStatus.Closed)
            .Select(p => new { p.FiscalYear, p.FiscalMonth })
            .ToListAsync(ct);

        foreach (var pair in itemPairs)
        {
            if (closedPeriods.Any(cp => cp.FiscalYear == pair.FiscalYear && cp.FiscalMonth == pair.FiscalMonth))
                return Result<TransferAccountMovementsResultWave04Dto>.Failure("No fue posible cambiar la cuenta. Contacte a soporte por favor");
        }

        var now = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(user) ? "system" : user;
        var targetCode = request.TargetAccountCode.Trim();
        var targetName = string.IsNullOrWhiteSpace(request.TargetAccountName) ? targetCode : request.TargetAccountName.Trim();

        foreach (var pair in itemPairs)
        {
            pair.Item.AccountCode = targetCode;
            pair.Item.AccountName = targetName;
            pair.Item.UpdatedAtUtc = now;
            pair.Item.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        var msg = itemPairs.Count == 1 ? "Cuenta actualizada correctamente" : "Cuentas actualizadas correctamente";
        return Result<TransferAccountMovementsResultWave04Dto>.Success(
            new TransferAccountMovementsResultWave04Dto(itemPairs.Count, targetCode, msg));
    }
}
