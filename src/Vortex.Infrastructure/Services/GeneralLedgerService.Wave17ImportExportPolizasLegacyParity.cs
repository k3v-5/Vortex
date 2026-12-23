using System;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class GeneralLedgerService
{
    public async Task<Result<int>> ImportOrVerifyJournalVoucherWave17Async(
        int companyId, JournalVoucherImportWave17Request request, string user = "system", CancellationToken ct = default)
    {
        if (request.TotalDebits != request.TotalCredits)
            return Result<int>.Failure("Error: Al llenar datos de la poliza", "UNBALANCED_JOURNAL_VOUCHER");

        var now = DateTime.UtcNow;
        var entry = new AccountingJournalEntry
        {
            CompanyId = companyId,
            Folio = request.Folio.Trim(),
            Series = string.IsNullOrWhiteSpace(request.Series) ? "IMP" : request.Series.Trim(),
            EntryDateUtc = now,
            FiscalYear = now.Year,
            FiscalMonth = now.Month,
            Concept = request.Concept.Trim(),
            TotalDebits = request.TotalDebits,
            TotalCredits = request.TotalCredits,
            SourceModule = "IMPORTACION_WAVE17",
            CreatedAtUtc = now,
            CreatedBy = user
        };
        _dbContext.AccountingJournalEntries.Add(entry);
        await _dbContext.SaveChangesAsync(ct);

        return Result<int>.Success(entry.Id);
    }
}
