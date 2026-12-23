using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class InvoiceService
{
    public async Task<Result<IReadOnlyList<ArAgingCfdiItemWave17Dto>>> GetArAgingAndCfdiReportWave17Async(
        int companyId, string? customerFilter = null, CancellationToken ct = default)
    {
        var query = _context.AccountsReceivableInvoices.AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted);

        if (!string.IsNullOrWhiteSpace(customerFilter))
        {
            var q = customerFilter.Trim();
            query = query.Where(x => x.CustomerName.Contains(q) || x.InvoiceFolio.Contains(q) || x.FiscalUuid.Contains(q));
        }

        var rows = await query
            .OrderByDescending(x => x.OverdueDays)
            .Take(200)
            .Select(x => new ArAgingCfdiItemWave17Dto(
                x.Id, x.InvoiceFolio, x.FiscalUuid, x.CustomerName, x.TotalAmount, x.OutstandingBalance, x.OverdueDays))
            .ToListAsync(ct);

        return Result<IReadOnlyList<ArAgingCfdiItemWave17Dto>>.Success(rows);
    }
}
