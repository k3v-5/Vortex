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
    public async Task<Result<IReadOnlyList<FinancialStatementAccountRowWave07Dto>>> GetFinancialStatementAccountsWave07Async(
        int companyId, string statementType = "BALANCE", string? search = null, CancellationToken ct = default)
    {
        var query = _dbContext.GeneralLedgerAccounts.AsNoTracking()
            .Where(a => a.CompanyId == companyId && !a.IsDeleted);

        var st = (statementType ?? "BALANCE").Trim().ToUpperInvariant();
        if (st == "RESULTADOS")
            query = query.Where(a => a.Classification == AccountClassification.ResultadosAcreedoras || a.Classification == AccountClassification.ResultadosDeudoras);
        else
            query = query.Where(a => a.Classification == AccountClassification.Activo || a.Classification == AccountClassification.Pasivo || a.Classification == AccountClassification.Capital);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(a => a.AccountCode.ToLower().Contains(term) || a.AccountName.ToLower().Contains(term));
        }

        var list = await query.OrderBy(a => a.AccountCode).Take(300).ToListAsync(ct);
        var rows = list.Select(a => new FinancialStatementAccountRowWave07Dto(
            a.Id, a.AccountCode, a.AccountName, a.Classification.ToString(),
            a.Nature.ToString(), a.IsPostable, a.SatGroupCode)).ToList();

        return Result<IReadOnlyList<FinancialStatementAccountRowWave07Dto>>.Success(rows);
    }

    public async Task<Result<LegacyPickActionResultWave07Dto>> UpdateFinancialStatementAccountMappingWave07Async(
        int companyId, ToggleFinancialAccountMappingWave07Request request, string user = "system", CancellationToken ct = default)
    {
        var account = await _dbContext.GeneralLedgerAccounts
            .FirstOrDefaultAsync(a => a.Id == request.AccountId && a.CompanyId == companyId && !a.IsDeleted, ct);
        if (account is null)
            return Result<LegacyPickActionResultWave07Dto>.Failure("Cuenta contable no encontrada.");

        account.IsPostable = request.IncludeInStatement;
        account.UpdatedAtUtc = DateTime.UtcNow;
        account.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user;
        await _dbContext.SaveChangesAsync(ct);

        var msg = request.IncludeInStatement
            ? $"Cuenta {account.AccountCode} agregada a {request.StatementType}."
            : $"Cuenta {account.AccountCode} retirada de {request.StatementType}.";
        return Result<LegacyPickActionResultWave07Dto>.Success(new LegacyPickActionResultWave07Dto(true, account.Id, msg));
    }

    public async Task<Result<IReadOnlyList<AccountingAuxRowWave07Dto>>> GetAccountingAuxiliaryWave07Async(
        int companyId, string? accountCode = null, bool fiscalOnly = false,
        DateTime? fromUtc = null, DateTime? toUtc = null, CancellationToken ct = default)
    {
        var query = from item in _dbContext.AccountingJournalEntryItems.AsNoTracking()
                    join entry in _dbContext.AccountingJournalEntries.AsNoTracking() on item.AccountingJournalEntryId equals entry.Id
                    where !item.IsDeleted && !entry.IsDeleted && entry.CompanyId == companyId
                    select new { Item = item, Entry = entry };

        if (fiscalOnly)
            query = query.Where(x => x.Entry.FiscalBalanceEnabled);
        if (!string.IsNullOrWhiteSpace(accountCode))
        {
            var code = accountCode.Trim().ToLower();
            query = query.Where(x => x.Item.AccountCode.ToLower().Contains(code) || x.Item.AccountName.ToLower().Contains(code));
        }
        if (fromUtc.HasValue)
            query = query.Where(x => x.Entry.EntryDateUtc >= fromUtc.Value);
        if (toUtc.HasValue)
            query = query.Where(x => x.Entry.EntryDateUtc <= toUtc.Value);

        var rows = await query.OrderByDescending(x => x.Entry.EntryDateUtc).Take(300)
            .Select(x => new AccountingAuxRowWave07Dto(
                x.Item.Id, x.Entry.Id, x.Entry.Folio, x.Entry.EntryDateUtc,
                x.Item.AccountCode, x.Item.AccountName, x.Item.Debit, x.Item.Credit, x.Item.LineConcept))
            .ToListAsync(ct);

        return Result<IReadOnlyList<AccountingAuxRowWave07Dto>>.Success(rows);
    }
}
